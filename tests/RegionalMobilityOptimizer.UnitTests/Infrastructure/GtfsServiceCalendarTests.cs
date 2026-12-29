using System.IO.Compression;
using System.Text;
using RegionalMobilityOptimizer.Infrastructure.Gtfs;

namespace RegionalMobilityOptimizer.UnitTests.Infrastructure;

public sealed class GtfsServiceCalendarTests
{
    private const string CalendarHeader =
        "service_id,monday,tuesday,wednesday,thursday," +
        "friday,saturday,sunday,start_date,end_date\n";

    private const string ExceptionHeader =
        "service_id,date,exception_type\n";

    private static ZipArchive CreateArchive(
        string? calendarRows,
        string? exceptionRows)
    {
        var archive = new ZipArchive(
            new MemoryStream(),
            ZipArchiveMode.Update);

        if (calendarRows is not null)
        {
            AddEntry(
                archive,
                "calendar.txt",
                CalendarHeader + calendarRows);
        }

        if (exceptionRows is not null)
        {
            AddEntry(
                archive,
                "calendar_dates.txt",
                ExceptionHeader + exceptionRows);
        }

        return archive;
    }

    private static void AddEntry(
        ZipArchive archive,
        string name,
        string content)
    {
        using Stream stream = archive.CreateEntry(name).Open();

        stream.Write(Encoding.UTF8.GetBytes(content));
    }

    [Theory]
    [InlineData(3, null)]
    [InlineData(4, "MON")]
    [InlineData(5, "TUE")]
    [InlineData(6, "WED")]
    [InlineData(7, "THU")]
    [InlineData(8, "FRI")]
    [InlineData(9, "SAT")]
    [InlineData(10, "SUN")]
    [InlineData(11, null)]
    public void GetActiveServiceIds_RespectsWeekdaysAndInclusiveDates(
        int day,
        string? expected)
    {
        using ZipArchive archive = CreateArchive(
            "MON,1,0,0,0,0,0,0,20270104,20270110\n" +
            "TUE,0,1,0,0,0,0,0,20270104,20270110\n" +
            "WED,0,0,1,0,0,0,0,20270104,20270110\n" +
            "THU,0,0,0,1,0,0,0,20270104,20270110\n" +
            "FRI,0,0,0,0,1,0,0,20270104,20270110\n" +
            "SAT,0,0,0,0,0,1,0,20270104,20270110\n" +
            "SUN,0,0,0,0,0,0,1,20270104,20270110\n",
            null);

        GtfsServiceCalendar calendar =
            GtfsServiceCalendar.Load(archive);

        IReadOnlySet<string> active =
            calendar.GetActiveServiceIds(
                new DateOnly(2027, 1, day));

        if (expected is null)
        {
            Assert.Empty(active);
        }
        else
        {
            Assert.Equal(expected, Assert.Single(active));
        }
    }

    [Fact]
    public void Exceptions_OverrideRegularService()
    {
        using ZipArchive archive = CreateArchive(
            "REGULAR,1,1,1,1,1,0,0,20270104,20270110\n",
            "REGULAR,20270104,2\n" +
            "REGULAR,20270109,1\n" +
            "REGULAR,20270111,1\n" +
            "SPECIAL,20270104,1\n" +
            "REMOVAL_ONLY,20270104,2\n");

        GtfsServiceCalendar calendar =
            GtfsServiceCalendar.Load(archive);

        Assert.True(calendar.DefinesService("REGULAR"));
        Assert.True(calendar.DefinesService("SPECIAL"));
        Assert.False(calendar.DefinesService("REMOVAL_ONLY"));
        Assert.False(calendar.DefinesService("UNKNOWN"));

        Assert.True(
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 4))
                .SetEquals(new[] { "SPECIAL" }));

        Assert.True(
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 5))
                .SetEquals(new[] { "REGULAR" }));

        Assert.True(
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 9))
                .SetEquals(new[] { "REGULAR" }));

        Assert.Empty(
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 10)));

        Assert.True(
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 11))
                .SetEquals(new[] { "REGULAR" }));
    }

    [Fact]
    public void Load_SupportsExceptionOnlyCalendar()
    {
        using ZipArchive archive = CreateArchive(
            null,
            "SPECIAL,20280229,1\n");

        GtfsServiceCalendar calendar =
            GtfsServiceCalendar.Load(archive);

        Assert.True(calendar.DefinesService("SPECIAL"));

        Assert.True(
            calendar.GetActiveServiceIds(new DateOnly(2028, 2, 29))
                .SetEquals(new[] { "SPECIAL" }));

        Assert.Empty(
            calendar.GetActiveServiceIds(new DateOnly(2028, 2, 28)));

        Assert.Empty(
            calendar.GetActiveServiceIds(new DateOnly(2028, 3, 1)));
    }

    [Fact]
    public void ServiceIdentifiers_PreserveSourceIdentity()
    {
        using ZipArchive archive = CreateArchive(
            "001,1,1,1,1,1,1,1,20270101,20270131\n" +
            "1,1,1,1,1,1,1,1,20270101,20270131\n" +
            "ABC,1,1,1,1,1,1,1,20270101,20270131\n" +
            "abc,1,1,1,1,1,1,1,20270101,20270131\n",
            "ABC,20270104,2\n");

        GtfsServiceCalendar calendar =
            GtfsServiceCalendar.Load(archive);

        Assert.True(calendar.DefinesService("ABC"));
        Assert.True(calendar.DefinesService("abc"));
        Assert.False(calendar.DefinesService(" ABC"));

        Assert.True(
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 4))
                .SetEquals(new[] { "001", "1", "abc" }));
    }

    [Fact]
    public void Queries_DoNotModifyCalendarState()
    {
        using ZipArchive archive = CreateArchive(
            "REGULAR,1,1,1,1,1,1,1,20270101,20270131\n",
            "REGULAR,20270104,2\n" +
            "SPECIAL,20270104,1\n");

        GtfsServiceCalendar calendar =
            GtfsServiceCalendar.Load(archive);

        DateOnly firstDate = new(2027, 1, 4);

        IReadOnlySet<string> first =
            calendar.GetActiveServiceIds(firstDate);

        IReadOnlySet<string> second =
            calendar.GetActiveServiceIds(new DateOnly(2027, 1, 5));

        IReadOnlySet<string> repeated =
            calendar.GetActiveServiceIds(firstDate);

        Assert.True(first.SetEquals(new[] { "SPECIAL" }));
        Assert.True(second.SetEquals(new[] { "REGULAR" }));
        Assert.True(repeated.SetEquals(first));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData(
        "R,1,1,1,1,1,1,1,20270110,20270101\n",
        null)]
    [InlineData(
        "R,1,1,1,1,1,1,1,20270229,20270301\n",
        null)]
    [InlineData(
        "R,1,1,1,1,1,1,1,2027-01-04,20270131\n",
        null)]
    [InlineData(
        "R,2,1,1,1,1,1,1,20270101,20270131\n",
        null)]
    [InlineData(
        " ,1,1,1,1,1,1,1,20270101,20270131\n",
        null)]
    [InlineData(
        "R,1,1,1,1,1,1,1,20270101,20270131\n" +
        "R,1,1,1,1,1,1,1,20270101,20270131\n",
        null)]
    [InlineData(null, "R,20270229,1\n")]
    [InlineData(null, "R,20270104,3\n")]
    [InlineData(null, "R,20270104,1\nR,20270104,1\n")]
    [InlineData(null, "R,20270104,1\nR,20270104,2\n")]
    [InlineData(null, ",20270104,1\n")]
    [InlineData(null, "R,2027014,1\n")]
    public void Load_RejectsInvalidCalendarData(
        string? calendarRows,
        string? exceptionRows)
    {
        using ZipArchive archive =
            CreateArchive(calendarRows, exceptionRows);

        Assert.Throws<InvalidDataException>(
            () => GtfsServiceCalendar.Load(archive));
    }
}

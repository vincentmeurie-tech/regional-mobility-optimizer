using System.Collections.Frozen;
using System.Globalization;
using System.IO.Compression;

namespace RegionalMobilityOptimizer.Infrastructure.Gtfs;

public sealed class GtfsServiceCalendar
{
    private static readonly string[] CalendarRequiredColumns =
    [
        "service_id",
        "monday",
        "tuesday",
        "wednesday",
        "thursday",
        "friday",
        "saturday",
        "sunday",
        "start_date",
        "end_date"
    ];

    private static readonly string[] CalendarDatesRequiredColumns =
    [
        "service_id",
        "date",
        "exception_type"
    ];

    private readonly record struct CalendarRule(
        string ServiceId,
        DayOfWeekMask Weekdays,
        DateOnly StartDate,
        DateOnly EndDate
    );

    [Flags]
    private enum DayOfWeekMask : byte
    {
        None = 0,
        Sunday = 1 << 0,
        Monday = 1 << 1,
        Tuesday = 1 << 2,
        Wednesday = 1 << 3,
        Thursday = 1 << 4,
        Friday = 1 << 5,
        Saturday = 1 << 6
    }

    private readonly FrozenSet<string> _definedServices;
    private readonly IReadOnlyList<CalendarRule> _rules;
    private readonly FrozenDictionary<DateOnly, FrozenSet<string>> _addedByDate;
    private readonly FrozenDictionary<DateOnly, FrozenSet<string>> _removedByDate;

    private GtfsServiceCalendar(
        FrozenSet<string> definedServices,
        IReadOnlyList<CalendarRule> rules,
        FrozenDictionary<DateOnly, FrozenSet<string>> addedByDate,
        FrozenDictionary<DateOnly, FrozenSet<string>> removedByDate
    )
    {
        _definedServices = definedServices;
        _rules = rules;
        _addedByDate = addedByDate;
        _removedByDate = removedByDate;
    }

    public static GtfsServiceCalendar Load(ZipArchive archive)
    {
        ArgumentNullException.ThrowIfNull(archive);

        bool hasCalendar = HasUniqueEntry(archive, "calendar.txt");
        bool hasCalendarDates = HasUniqueEntry(archive, "calendar_dates.txt");

        if (!hasCalendar && !hasCalendarDates)
        {
            throw new InvalidDataException($"GTFS archive must contain at least 'calendar.txt' or 'calendar_dates.txt'.");
        }

        var definedServices = new HashSet<string>(StringComparer.Ordinal);
        var rules = new List<CalendarRule>();

        if (hasCalendar)
        {
            IReadOnlyList<IReadOnlyDictionary<string, string>> rows =
                GtfsCsvReader.Read(archive, "calendar.txt", CalendarRequiredColumns);

            foreach (IReadOnlyDictionary<string, string> row in rows)
            {
                string serviceId = ValidateServiceId(row["service_id"], "calendar.txt");

                if (!definedServices.Add(serviceId))
                {
                    throw new InvalidDataException($"Duplicate service_id '{serviceId}' in 'calendar.txt'.");
                }

                DayOfWeekMask mask = DayOfWeekMask.None;
                mask |= ParseWeekdayFlag(row["monday"], DayOfWeekMask.Monday, "monday");
                mask |= ParseWeekdayFlag(row["tuesday"], DayOfWeekMask.Tuesday, "tuesday");
                mask |= ParseWeekdayFlag(row["wednesday"], DayOfWeekMask.Wednesday, "wednesday");
                mask |= ParseWeekdayFlag(row["thursday"], DayOfWeekMask.Thursday, "thursday");
                mask |= ParseWeekdayFlag(row["friday"], DayOfWeekMask.Friday, "friday");
                mask |= ParseWeekdayFlag(row["saturday"], DayOfWeekMask.Saturday, "saturday");
                mask |= ParseWeekdayFlag(row["sunday"], DayOfWeekMask.Sunday, "sunday");

                DateOnly startDate = ParseGtfsDate(row["start_date"], "start_date");
                DateOnly endDate = ParseGtfsDate(row["end_date"], "end_date");

                if (endDate < startDate)
                {
                    throw new InvalidDataException($"Invalid date range for service '{serviceId}': end_date '{endDate}' is before start_date '{startDate}'.");
                }

                rules.Add(new CalendarRule(serviceId, mask, startDate, endDate));
            }
        }

        var addedByDateBuilder = new Dictionary<DateOnly, HashSet<string>>();
        var removedByDateBuilder = new Dictionary<DateOnly, HashSet<string>>();
        var seenExceptions = new HashSet<(string ServiceId, DateOnly Date)>();

        if (hasCalendarDates)
        {
            IReadOnlyList<IReadOnlyDictionary<string, string>> rows =
                GtfsCsvReader.Read(archive, "calendar_dates.txt", CalendarDatesRequiredColumns);

            foreach (IReadOnlyDictionary<string, string> row in rows)
            {
                string serviceId = ValidateServiceId(row["service_id"], "calendar_dates.txt");
                DateOnly date = ParseGtfsDate(row["date"], "date");
                int exceptionType = ParseExceptionType(row["exception_type"]);

                if (!seenExceptions.Add((serviceId, date)))
                {
                    throw new InvalidDataException($"Duplicate exception for service '{serviceId}' on date '{date:yyyyMMdd}'.");
                }

                if (exceptionType == 1)
                {
                    definedServices.Add(serviceId);
                    AddToDateMap(addedByDateBuilder, date, serviceId);
                }
                else
                {
                    AddToDateMap(removedByDateBuilder, date, serviceId);
                }
            }
        }

        FrozenDictionary<DateOnly, FrozenSet<string>> addedByDate = addedByDateBuilder
            .ToFrozenDictionary(kvp => kvp.Key, kvp => kvp.Value.ToFrozenSet(StringComparer.Ordinal));

        FrozenDictionary<DateOnly, FrozenSet<string>> removedByDate = removedByDateBuilder
            .ToFrozenDictionary(kvp => kvp.Key, kvp => kvp.Value.ToFrozenSet(StringComparer.Ordinal));

        if (rules.Count == 0 && seenExceptions.Count == 0)
        {
            throw new InvalidDataException(
                "GTFS calendar contains no service rules in 'calendar.txt' or exceptions in 'calendar_dates.txt'.");
        }

        return new GtfsServiceCalendar(
            definedServices.ToFrozenSet(StringComparer.Ordinal),
            rules,
            addedByDate,
            removedByDate
        );
    }

    public bool DefinesService(string serviceId)
    {
        if (string.IsNullOrEmpty(serviceId))
        {
            return false;
        }

        return _definedServices.Contains(serviceId);
    }

    public IReadOnlySet<string> GetActiveServiceIds(DateOnly serviceDate)
    {
        var active = new HashSet<string>(StringComparer.Ordinal);
        DayOfWeekMask targetMask = ToMask(serviceDate.DayOfWeek);

        foreach (CalendarRule rule in _rules)
        {
            if (serviceDate >= rule.StartDate &&
                serviceDate <= rule.EndDate &&
                (rule.Weekdays & targetMask) != 0)
            {
                active.Add(rule.ServiceId);
            }
        }

        if (_removedByDate.TryGetValue(serviceDate, out FrozenSet<string>? removed))
        {
            active.ExceptWith(removed);
        }

        if (_addedByDate.TryGetValue(serviceDate, out FrozenSet<string>? added))
        {
            active.UnionWith(added);
        }

        return active;
    }

    private static bool HasUniqueEntry(ZipArchive archive, string entryName)
    {
        int count = 0;
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (string.Equals(entry.FullName, entryName, StringComparison.Ordinal))
            {
                count++;
                if (count > 1)
                {
                    throw new InvalidDataException($"Duplicate GTFS entry '{entryName}' found in the archive.");
                }
            }
        }
        return count == 1;
    }

    private static string ValidateServiceId(string value, string sourceName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidDataException($"Missing or blank service_id in '{sourceName}'.");
        }

        return value;
    }

    private static DayOfWeekMask ParseWeekdayFlag(string value, DayOfWeekMask flag, string columnName)
    {
        return value switch
        {
            "1" => flag,
            "0" => DayOfWeekMask.None,
            _ => throw new InvalidDataException(
                $"Invalid weekday value '{value}' for column '{columnName}'. Expected '0' or '1'. "
            )
        };
    }

    private static DateOnly ParseGtfsDate(string value, string columnName)
    {
        if (value.Length != 8 ||
            !value.All(char.IsAsciiDigit) ||
            !DateOnly.TryParseExact(
                value,
                "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date
            ))
        {
            throw new InvalidDataException($"Invalid GTFS date '{value}' for column '{columnName}'. Expected YYYYMMDD.");
        }

        return date;
    }

    private static int ParseExceptionType(string value)
    {
        return value switch
        {
            "1" => 1,
            "2" => 2,
            _ => throw new InvalidDataException(
                $"Invalid exception_type '{value}'. Expected '1' or '2'."
            )
        };
    }

    private static void AddToDateMap(
        Dictionary<DateOnly, HashSet<string>> map,
        DateOnly date,
        string serviceId
    )
    {
        if (!map.TryGetValue(date, out HashSet<string>? set))
        {
            set = new HashSet<string>(StringComparer.Ordinal);
            map[date] = set;
        }

        set.Add(serviceId);
    }

    private static DayOfWeekMask ToMask(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Sunday => DayOfWeekMask.Sunday,
        DayOfWeek.Monday => DayOfWeekMask.Monday,
        DayOfWeek.Tuesday => DayOfWeekMask.Tuesday,
        DayOfWeek.Wednesday => DayOfWeekMask.Wednesday,
        DayOfWeek.Thursday => DayOfWeekMask.Thursday,
        DayOfWeek.Friday => DayOfWeekMask.Friday,
        DayOfWeek.Saturday => DayOfWeekMask.Saturday,
        _ => DayOfWeekMask.None
    };
}

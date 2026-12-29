using System.IO.Compression;
using System.Text;
using RegionalMobilityOptimizer.Infrastructure.Gtfs;

namespace RegionalMobilityOptimizer.UnitTests.Infrastructure;

public sealed class GtfsCsvReaderTests
{
    private static ZipArchive CreateArchive()
    {
        return new ZipArchive(
            new MemoryStream(),
            ZipArchiveMode.Update);
    }

    private static void AddEntry(
        ZipArchive archive,
        string name,
        byte[] content)
    {
        ZipArchiveEntry entry = archive.CreateEntry(name);

        using Stream stream = entry.Open();

        stream.Write(content);
    }

    private static void AddTextEntry(
        ZipArchive archive,
        string name,
        string content)
    {
        AddEntry(archive, name, Encoding.UTF8.GetBytes(content));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Read_PreservesRawValues(bool withBom)
    {
        using ZipArchive archive = CreateArchive();

        string csv =
            "stop_id,stop_name,agency_id,note\r\n" +
            "001,\"\u677E\u672C,\"\"Hub\"\"\",operator\t,\r\n" +
            "ABC,Second stop, operator ,value\r\n";

        byte[] content = Encoding.UTF8.GetBytes(csv);

        if (withBom)
        {
            content = new byte[] { 0xEF, 0xBB, 0xBF }
                .Concat(content)
                .ToArray();
        }

        AddEntry(archive, "stops.txt", content);

        var rows = GtfsCsvReader.Read(
            archive,
            "stops.txt",
            "stop_id",
            "stop_name");

        Assert.Equal(2, rows.Count);
        Assert.Equal("001", rows[0]["stop_id"]);
        Assert.Equal("\u677E\u672C,\"Hub\"", rows[0]["stop_name"]);
        Assert.Equal("operator\t", rows[0]["agency_id"]);
        Assert.Equal("", rows[0]["note"]);
        Assert.Equal("ABC", rows[1]["stop_id"]);
        Assert.Equal(" operator ", rows[1]["agency_id"]);

        // Reading a table must not dispose the caller's archive.
        Assert.Equal(
            2,
            GtfsCsvReader.Read(archive, "stops.txt", "stop_id").Count);
    }

    [Fact]
    public void Read_AcceptsHeaderOnlyTable()
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(archive, "transfers.txt", "from_stop_id,to_stop_id\n");

        Assert.Empty(
            GtfsCsvReader.Read(
                archive,
                "transfers.txt",
                "from_stop_id",
                "to_stop_id"));
    }

    [Theory]
    [InlineData("missing.txt")]
    [InlineData("STOPS.TXT")]
    public void Read_RejectsMissingExactEntry(string entryName)
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(archive, "stops.txt", "stop_id\n001\n");

        Assert.Throws<InvalidDataException>(
            () => GtfsCsvReader.Read(
                archive,
                entryName,
                "stop_id"));
    }

    [Fact]
    public void Read_RejectsDuplicateEntries()
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(archive, "stops.txt", "stop_id\n001\n");
        AddTextEntry(archive, "stops.txt", "stop_id\n002\n");

        Assert.Throws<InvalidDataException>(
            () => GtfsCsvReader.Read(
                archive,
                "stops.txt",
                "stop_id"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("stop_id,stop_id\n001,002\n")]
    [InlineData("STOP_ID,name\n001,Stop\n")]
    [InlineData("stop_id,name\n001,Stop,extra\n")]
    [InlineData("stop_id,name\n001\n")]
    [InlineData("stop_id,name\n001,\"unclosed\n")]
    [InlineData("stop_id,\n001,Stop\n")]
    public void Read_RejectsMalformedTables(string csv)
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(archive, "stops.txt", csv);

        Assert.Throws<InvalidDataException>(
            () => GtfsCsvReader.Read(
                archive,
                "stops.txt",
                "stop_id"));
    }

    [Fact]
    public void Read_RejectsInvalidUtf8()
    {
        using ZipArchive archive = CreateArchive();

        byte[] content = Encoding.UTF8
            .GetBytes("stop_id,name\n001,")
            .Concat(new byte[] { 0xFF, 0x0A })
            .ToArray();

        AddEntry(archive, "stops.txt", content);

        Assert.Throws<InvalidDataException>(
            () => GtfsCsvReader.Read(
                archive,
                "stops.txt",
                "stop_id"));
    }

    [Theory]
    [InlineData("stop_id,name\n001,Matsu\"moto\n")]
    [InlineData("stop_id,name\n001,\"Stop\"XYZ\n")]
    [InlineData("stop_id,name\n001,\"Stop\" \n")]
    [InlineData("stop_id,name\n001,\"\"XYZ\n")]
    [InlineData("stop_id,name\n001,\"First\nSecond\"\n")]
    [InlineData("stop_id,name\n001,\"First\rSecond\"\n")]
    [InlineData("stop_id,name\r001,Stop\r")]
    public void Read_RejectsInvalidCsvTransitions(string csv)
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(archive, "stops.txt", csv);

        Assert.Throws<InvalidDataException>(
            () => GtfsCsvReader.Read(
                archive,
                "stops.txt",
                "stop_id"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("\n")]
    public void Read_AcceptsQuotedEmptyAndFinalFields(
        string finalTerminator)
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(
            archive,
            "stops.txt",
            "stop_id,name,note\n001,\"\",\"end\"" + finalTerminator);

        var rows = GtfsCsvReader.Read(
            archive,
            "stops.txt",
            "stop_id");

        var row = Assert.Single(rows);

        Assert.Equal("001", row["stop_id"]);
        Assert.Equal("", row["name"]);
        Assert.Equal("end", row["note"]);
    }

    [Fact]
    public void Read_RejectsNullRequiredColumns()
    {
        using ZipArchive archive = CreateArchive();

        AddTextEntry(archive, "stops.txt", "stop_id\n001\n");

        Assert.Throws<ArgumentNullException>(
            () => GtfsCsvReader.Read(
                archive,
                "stops.txt",
                requiredColumns: null!));
    }
}

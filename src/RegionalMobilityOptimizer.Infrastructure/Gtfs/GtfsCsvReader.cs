using System.Collections.ObjectModel;
using System.IO.Compression;
using System.Text;

namespace RegionalMobilityOptimizer.Infrastructure.Gtfs;

public static class GtfsCsvReader
{
    private enum ParserState
    {
        FieldStart,
        UnquotedField,
        QuotedField,
        AfterClosingField
    }

    public static IReadOnlyList<IReadOnlyDictionary<string, string>> Read(
        ZipArchive archive,
        string entryName,
        params string[] requiredColumns)
    {
        ArgumentNullException.ThrowIfNull(archive);
        ArgumentException.ThrowIfNullOrEmpty(entryName);
        ArgumentNullException.ThrowIfNull(requiredColumns);

        ZipArchiveEntry entry = ResolveUniqueEntry(archive, entryName);

        string text = DecodeEntryUtf8(entry);

        List<IReadOnlyList<string>> records = ParseCsvRecords(text, entryName);

        if (records.Count == 0)
        {
            throw new InvalidDataException($"GTFS table '{entryName}' is empty.");
        }

        IReadOnlyList<string> headers = records[0];
        ValidateHeaders(headers, requiredColumns, entryName);

        var result = new List<IReadOnlyDictionary<string, string>>(records.Count - 1);

        for (int rowIndex = 1; rowIndex < records.Count; rowIndex++)
        {
            IReadOnlyList<string> fields = records[rowIndex];

            if (fields.Count != headers.Count)
            {
                throw new InvalidDataException($"GTFS table '{entryName}' row {rowIndex + 1} has {fields.Count} columns, expected {headers.Count}.");
            }

            var row = new Dictionary<string, string>(headers.Count, StringComparer.Ordinal);
            for (int colIndex = 0; colIndex < headers.Count; colIndex++)
            {
                row[headers[colIndex]] = fields[colIndex];
            }

            result.Add(new ReadOnlyDictionary<string, string>(row));
        }
        return result.AsReadOnly();
    }

    private static ZipArchiveEntry ResolveUniqueEntry(ZipArchive archive, string entryName)
    {
        ZipArchiveEntry[] matches = archive.Entries
            .Where(e => string.Equals(e.FullName, entryName, StringComparison.Ordinal))
            .ToArray();

        if (matches.Length == 0)
        {
            throw new InvalidDataException(
                $"Required GTFS entry '{entryName}' was not found in the archive."
            );
        }

        if (matches.Length > 1)
        {
            throw new InvalidDataException(
                $"Duplicate GTFS entry '{entryName}' found in the archive"
            );
        }

        return matches[0];
    }

    private static string DecodeEntryUtf8(ZipArchiveEntry entry)
    {
        byte[] bytes;

        try
        {
            using Stream stream = entry.Open();
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            bytes = ms.ToArray();
        } catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            throw new InvalidDataException($"Failed to read archive entry '{entry.FullName}'.", ex);
        }

        var strictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        try
        {
            string decoded = strictUtf8.GetString(bytes);
            return decoded.StartsWith('\uFEFF') ? decoded[1..] : decoded;
        }
        catch (DecoderFallbackException ex)
        {
            throw new InvalidDataException($"Archive entry '{entry.FullName}' contains invalid UTF-8.", ex);
        }
    }

    private static void ValidateHeaders(
        IReadOnlyList<string> headers,
        string[] requiredColumns,
        string entryName
    )
    {
        if (headers.Count == 0)
        {
            throw new InvalidDataException($"GTFS table '{entryName}' has no header columns.");
        }

        var seen = new HashSet<string>(headers.Count, StringComparer.Ordinal);
        foreach (string header in headers)
        {
            if (string.IsNullOrEmpty(header))
            {
                throw new InvalidDataException($"GTFS table '{entryName}' contains an empty column header.");
            }
            if (!seen.Add(header))
            {
                throw new InvalidDataException($"GTFS table '{entryName}' contains duplicate column '{header}'.");
            }
        }

        foreach (string required in requiredColumns)
        {
            if (!seen.Contains(required))
            {
                throw new InvalidDataException($"GTFS table '{entryName}' is missing required column '{required}'.");
            }
        }
    }

    private static List<IReadOnlyList<string>> ParseCsvRecords(string text, string entryName)
    {
        var records = new List<IReadOnlyList<string>>();
        var currentRecord = new List<string>();
        var field = new StringBuilder();

        ParserState state = ParserState.FieldStart;
        int i = 0;

        while (i < text.Length)
        {
            char c = text[i];

            switch (state)
            {
                case ParserState.FieldStart:
                    if (c == '"')
                    {
                        state = ParserState.QuotedField;
                        i++;
                    }
                    else if (c == ',')
                    {
                        currentRecord.Add(field.ToString());
                        field.Clear();
                        i++;
                    }
                    else if (c == '\n')
                    {
                        currentRecord.Add(field.ToString());
                        field.Clear();
                        records.Add(currentRecord);
                        currentRecord = new List<string>();
                        i++;
                    }
                    else if (c == '\r')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '\n')
                        {
                            currentRecord.Add(field.ToString());
                            field.Clear();
                            records.Add(currentRecord);
                            currentRecord = new List<string>();
                            i += 2;
                        }
                        else
                        {
                            throw new InvalidDataException(
                                $"GTFS Table '{entryName}' contains an unsupported lone CR line ending."
                            );
                        }
                    }
                    else
                    {
                        field.Append(c);
                        state = ParserState.UnquotedField;
                        i++;
                    }
                    break;

                case ParserState.UnquotedField:
                    if (c == '"')
                    {
                        throw new InvalidDataException($"GTFS table '{entryName}' contains an unescaped quote inside an unquoted field.");
                    }
                    if (c == ',')
                    {
                        currentRecord.Add(field.ToString());
                        field.Clear();
                        state = ParserState.FieldStart;
                        i++;
                    }
                    else if (c == '\n')
                    {
                        currentRecord.Add(field.ToString());
                        field.Clear();
                        records.Add(currentRecord);
                        currentRecord = new List<string>();
                        state = ParserState.FieldStart;
                        i++;
                    }
                    else if (c == '\r')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '\n')
                        {
                            currentRecord.Add(field.ToString());
                            field.Clear();
                            records.Add(currentRecord);
                            currentRecord = new List<string>();
                            state = ParserState.FieldStart;
                            i += 2;
                        }
                        else
                        {
                            throw new InvalidDataException($"GTFS Table '{entryName}' contains an unsupported CR line ending.");
                        }
                    }
                    else
                    {
                        field.Append(c);
                        i++;
                    }
                    break;

                case ParserState.QuotedField:
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i += 2;
                        }
                        else
                        {
                            state = ParserState.AfterClosingField;
                            i++;
                        }
                    }
                    else if (c == '\r' || c == '\n')
                    {
                        throw new InvalidDataException($"GTFS table '{entryName}' contains a line break inside a quoted field.");
                    }
                    else
                    {
                        field.Append(c);
                        i++;
                    }
                    break;

                case ParserState.AfterClosingField:
                    if (c == ',')
                    {
                        currentRecord.Add(field.ToString());
                        field.Clear();
                        state = ParserState.FieldStart;
                        i++;
                    }

                    else if (c == '\n')
                    {
                        currentRecord.Add(field.ToString());
                        field.Clear();
                        records.Add(currentRecord);
                        currentRecord = new List<string>();
                        state = ParserState.FieldStart;
                        i++;
                    }
                    else if (c == '\r')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '\n')
                        {
                            currentRecord.Add(field.ToString());
                            field.Clear();
                            records.Add(currentRecord);
                            currentRecord = new List<string>();
                            state = ParserState.FieldStart;
                            i += 2;
                        }
                        else
                        {
                            throw new InvalidDataException($"GTFS table '{entryName}' contains an unsupported CR line ending.");
                        }
                    }
                    else
                    {
                        throw new InvalidDataException($"GTFS table '{entryName}' contains unexpected data after a closing quote.");
                    }
                    break;
            }
        }

        if (state == ParserState.QuotedField)
        {
            throw new InvalidDataException($"GTFS table '{entryName}' contains an unclosed quoted field.");
        }

        if (state != ParserState.FieldStart || currentRecord.Count > 0)
        {
            currentRecord.Add(field.ToString());
            records.Add(currentRecord);
        }


        return records;
    }
}

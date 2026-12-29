using System.Globalization;
using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.Infrastructure.Gtfs;

public static class GtfsFieldParser
{
    public static ServiceDayTime? ParseTime(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        string[] parts = value.Split(':');
        if (parts.Length != 3)
        {
            throw new FormatException($"Invalid GTFS time format: '{value}'.");
        }

        string hoursPart = parts[0];
        string minutesPart = parts[1];
        string secondsPart = parts[2];

        if (!IsAsciiDigit(hoursPart) || minutesPart.Length != 2
        || !IsAsciiDigit(minutesPart) || secondsPart.Length != 2
        || !IsAsciiDigit(secondsPart))
        {
            throw new FormatException($"Invalid GTFS time format: '{value}'.");
        }

        int minutes = int.Parse(minutesPart, NumberStyles.None, CultureInfo.InvariantCulture);
        int seconds = int.Parse(secondsPart, NumberStyles.None, CultureInfo.InvariantCulture);

        if (minutes > 59 || seconds > 59)
        {
            throw new FormatException($"Out-of-range minutes or seconds in GTFS time: '{value}'");
        }

        long hours = long.Parse(hoursPart, NumberStyles.None, CultureInfo.InvariantCulture);

        long totalSeconds = checked(hours * 3_600L + minutes * 60L + seconds);
        return new ServiceDayTime(totalSeconds);
    }

    private static bool IsAsciiDigit(string s)
    {
        if (s.Length == 0)
        {
            return false;
        }

        foreach (char c in s)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        return true;
    }

    public static PassengerPermission ParsePassengerPermission(
        string? value)
    {
        switch (value)
        {
            case null:
            case "":
            case "0":
                return PassengerPermission.Allowed;
            case "1":
                return PassengerPermission.Prohibited;
            case "2":
            case "3":
                return PassengerPermission.Unresolved;
            default:
                throw new FormatException($"Invalid passenger permission: '{value}'");
        }
    }
}

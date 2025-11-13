namespace Infrastructure.Common;

public sealed class DateTimeConverter
{
    public static long ToUnixTimestamp(DateTime dateTime)
    {
        var vietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
        var dateVn = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var dateUtc = TimeZoneInfo.ConvertTimeToUtc(dateVn, vietnamTimeZone);

        return ((DateTimeOffset)dateUtc).ToUnixTimeSeconds();
    }
}

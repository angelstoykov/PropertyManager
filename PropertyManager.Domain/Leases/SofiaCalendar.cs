namespace PropertyManager.Domain.Leases
{
    public static class SofiaCalendar
    {
        public static TimeZoneInfo TimeZone { get; } = ResolveTimeZone();

        public static DateOnly Today() =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZone));

        public static DateOnly ToDateOnly(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc)
            {
                var sofia = TimeZoneInfo.ConvertTimeFromUtc(value, TimeZone);
                return DateOnly.FromDateTime(sofia);
            }

            return DateOnly.FromDateTime(value);
        }

        public static DateTime ToDateTime(DateOnly value) =>
            value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);

        private static TimeZoneInfo ResolveTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("FLE Standard Time");
            }
        }
    }
}

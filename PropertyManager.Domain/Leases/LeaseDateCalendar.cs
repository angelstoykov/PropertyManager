namespace PropertyManager.Domain.Leases
{
    /// <summary>
    /// Calendar arithmetic used for contract end dates and, later, "paid until".
    /// If the source day (29, 30 or 31) does not exist in the target month,
    /// the result is the 1st of the following month.
    /// </summary>
    public static class LeaseDateCalendar
    {
        public static DateOnly AddMonths(DateOnly date, int months)
        {
            var totalMonths = date.Year * 12 + (date.Month - 1) + months;
            var year = totalMonths / 12;
            var month = totalMonths % 12 + 1;
            if (month <= 0)
            {
                month += 12;
                year -= 1;
            }

            var daysInMonth = DateTime.DaysInMonth(year, month);
            if (date.Day <= daysInMonth)
                return new DateOnly(year, month, date.Day);

            return new DateOnly(year, month, 1).AddMonths(1);
        }

        public static DateOnly CalculateEffectiveTo(DateOnly effectiveFrom, int termMonths) =>
            AddMonths(effectiveFrom, termMonths).AddDays(-1);
    }
}

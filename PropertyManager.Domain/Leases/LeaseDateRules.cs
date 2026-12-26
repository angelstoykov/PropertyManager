namespace PropertyManager.Domain.Leases
{
    public static class LeaseDateRules
    {
        public const string SignedAtRequired = "Датата на сключване е задължителна.";
        public const string EffectiveFromRequired = "Датата на влизане в сила е задължителна.";
        public const string TermMonthsRequired = "Срокът е задължителен.";
        public const string EffectiveToRequired = "Крайната дата е задължителна.";
        public const string EffectiveFromBeforeSignedAt =
            "Датата на влизане в сила не може да е преди датата на сключване.";
        public const string EffectiveToNotAfterEffectiveFrom =
            "Крайната дата трябва да е след датата на влизане в сила.";
        public const string TermMonthsTooSmall = "Срокът трябва да е поне 1 месец.";

        public static string? Validate(
            DateTime? signedAt,
            DateTime? effectiveFrom,
            int? termMonths,
            DateTime? effectiveTo)
        {
            if (signedAt is null || signedAt.Value == default)
                return SignedAtRequired;
            if (effectiveFrom is null || effectiveFrom.Value == default)
                return EffectiveFromRequired;
            if (termMonths is null)
                return TermMonthsRequired;
            if (effectiveTo is null || effectiveTo.Value == default)
                return EffectiveToRequired;

            if (termMonths.Value < 1)
                return TermMonthsTooSmall;

            var signed = SofiaCalendar.ToDateOnly(signedAt.Value);
            var from = SofiaCalendar.ToDateOnly(effectiveFrom.Value);
            var to = SofiaCalendar.ToDateOnly(effectiveTo.Value);

            if (from < signed)
                return EffectiveFromBeforeSignedAt;
            if (to <= from)
                return EffectiveToNotAfterEffectiveFrom;

            return null;
        }
    }
}

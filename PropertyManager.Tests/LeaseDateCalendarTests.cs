using PropertyManager.Domain.Leases;
using Xunit;

namespace PropertyManager.Tests
{
    public class LeaseDateCalendarTests
    {
        [Theory]
        [InlineData(2026, 10, 1, 12, 2027, 9, 30)]
        [InlineData(2026, 10, 15, 6, 2027, 4, 14)]
        [InlineData(2027, 1, 31, 1, 2027, 2, 28)]
        [InlineData(2027, 12, 30, 2, 2028, 2, 29)]
        public void CalculateEffectiveTo_MatchesSpecificationExamples(
            int fromYear, int fromMonth, int fromDay,
            int termMonths,
            int toYear, int toMonth, int toDay)
        {
            var effectiveFrom = new DateOnly(fromYear, fromMonth, fromDay);

            var effectiveTo = LeaseDateCalendar.CalculateEffectiveTo(effectiveFrom, termMonths);

            Assert.Equal(new DateOnly(toYear, toMonth, toDay), effectiveTo);
        }

        [Fact]
        public void AddMonths_WhenDayExists_KeepsTheSameDay()
        {
            var result = LeaseDateCalendar.AddMonths(new DateOnly(2026, 10, 1), 12);

            Assert.Equal(new DateOnly(2027, 10, 1), result);
        }

        [Fact]
        public void AddMonths_WhenDayMissing_UsesFirstOfNextMonth()
        {
            var result = LeaseDateCalendar.AddMonths(new DateOnly(2027, 1, 31), 1);

            Assert.Equal(new DateOnly(2027, 3, 1), result);
        }
    }
}

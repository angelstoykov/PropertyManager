using PropertyManager.Domain.Leases;
using Xunit;

namespace PropertyManager.Tests
{
    public class LeaseDateRulesTests
    {
        [Fact]
        public void Validate_AcceptsContractSignedAndEffectiveOnTheSameDay()
        {
            var error = LeaseDateRules.Validate(
                new DateTime(2026, 9, 20),
                new DateTime(2026, 9, 20),
                12,
                new DateTime(2027, 9, 19));

            Assert.Null(error);
        }

        [Fact]
        public void Validate_RejectsEffectiveFromBeforeSignedAt()
        {
            var error = LeaseDateRules.Validate(
                new DateTime(2026, 9, 20),
                new DateTime(2026, 9, 19),
                12,
                new DateTime(2027, 9, 18));

            Assert.Equal(LeaseDateRules.EffectiveFromBeforeSignedAt, error);
        }

        [Fact]
        public void Validate_RejectsEffectiveToEqualToEffectiveFrom()
        {
            var error = LeaseDateRules.Validate(
                new DateTime(2026, 9, 20),
                new DateTime(2026, 10, 1),
                12,
                new DateTime(2026, 10, 1));

            Assert.Equal(LeaseDateRules.EffectiveToNotAfterEffectiveFrom, error);
        }

        [Fact]
        public void Validate_RejectsTermShorterThanOneMonth()
        {
            var error = LeaseDateRules.Validate(
                new DateTime(2026, 9, 20),
                new DateTime(2026, 10, 1),
                0,
                new DateTime(2027, 9, 30));

            Assert.Equal(LeaseDateRules.TermMonthsTooSmall, error);
        }

        [Fact]
        public void Validate_RejectsMissingSignedAt()
        {
            var error = LeaseDateRules.Validate(
                null,
                new DateTime(2026, 10, 1),
                12,
                new DateTime(2027, 9, 30));

            Assert.Equal(LeaseDateRules.SignedAtRequired, error);
        }
    }
}

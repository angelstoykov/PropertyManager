using PropertyManager.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PropertyManager.Domain.Models.Entities
{
    public class Lease
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;

        /// <summary>Kept in sync with <see cref="EffectiveFrom"/> for existing start-date usages.</summary>
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public DateTime SignedAt { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public int TermMonths { get; set; }
        public DateTime EffectiveTo { get; set; }
        public bool IsIndefinite { get; set; }

        public decimal MonthlyRent { get; set; }
        public decimal DepositAmount { get; set; }

        [Required]
        public LeaseStatus Status { get; set; }

        public ICollection<LeaseUnit> Units { get; set; } = new List<LeaseUnit>();
        public ICollection<RentPayment> Payments { get; set; } = new List<RentPayment>();
    }
}

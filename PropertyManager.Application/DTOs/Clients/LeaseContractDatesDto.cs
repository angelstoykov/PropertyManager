namespace PropertyManager.Application.DTOs.Clients
{
    public class LeaseContractDatesDto
    {
        public DateTime? SignedAt { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public int? TermMonths { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsIndefinite { get; set; }
    }
}

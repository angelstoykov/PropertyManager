namespace PropertyManager.Application.DTOs.Clients
{
    public class ClientLeaseDto
    {
        public int LeaseId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime SignedAt { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public int TermMonths { get; set; }
        public DateTime EffectiveTo { get; set; }
        public bool IsIndefinite { get; set; }
        public IReadOnlyList<ClientRentedUnitDto> Units { get; set; } = [];
    }
}

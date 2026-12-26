namespace PropertyManager.Application.DTOs.Clients
{
    public class AddRentedUnitDto : LeaseContractDatesDto
    {
        public int? LeaseId { get; set; }
        public DateTime? StartDate { get; set; }
    }
}

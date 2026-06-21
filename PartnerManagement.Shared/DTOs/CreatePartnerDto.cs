namespace PartnerManagement.Shared.DTOs
{
    public class CreatePartnerDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Address { get; set; }
        public required string PartnerNumber { get; set; }
        public string? CroatianPIN { get; set; }
        public int PartnerTypeId { get; set; }
        public required string CreatedByUser { get; set; }
        public bool IsForeign { get; set; }
        public required string ExternalCode { get; set; }
        public required string Gender { get; set; }
    }
}

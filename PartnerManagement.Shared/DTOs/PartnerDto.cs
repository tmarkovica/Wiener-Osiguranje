namespace PartnerManagement.Shared.DTOs
{
    public class PartnerDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string PartnerNumber { get; set; } = string.Empty;
        public string? CroatianPIN { get; set; }
        public int PartnerTypeId { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedByUser { get; set; } = string.Empty;
        public bool IsForeign { get; set; }
        public string ExternalCode { get; set; } = string.Empty;
        public char Gender { get; set; }
        public int PolicyCount { get; set; }
        public decimal TotalAmount { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public bool IsSpecial => PolicyCount > 5 || TotalAmount > 5000;
    }
}

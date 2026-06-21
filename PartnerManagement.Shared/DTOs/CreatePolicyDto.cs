namespace PartnerManagement.Shared.DTOs
{
    public class CreatePolicyDto
    {
        public int PartnerId { get; set; }
        public required string PolicyNumber { get; set; }
        public decimal Amount { get; set; }
    }
}

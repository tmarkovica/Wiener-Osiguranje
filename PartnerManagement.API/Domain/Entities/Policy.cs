namespace PartnerManagement.API.Domain.Entities
{
    public class Policy
    {
        public int Id { get; internal set; }
        public int PartnerId { get; internal set; }
        public string PolicyNumber { get; internal set; } = string.Empty;
        public decimal Amount { get; internal set; }
        public DateTime CreatedAtUtc { get; internal set; }

        // Parameterless constructor for Dapper and EF hydration
        public Policy() { }

        public Policy(
            int partnerId,
            string policyNumber,
            decimal amount)
        {
            PartnerId = partnerId;
            PolicyNumber = policyNumber ?? throw new ArgumentNullException(nameof(policyNumber));
            Amount = amount;
            CreatedAtUtc = DateTime.UtcNow;
        }
    }
}

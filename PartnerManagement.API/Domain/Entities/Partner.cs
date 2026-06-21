namespace PartnerManagement.API.Domain.Entities
{
    /// <summary>
    /// Partner Aggregate Root - represents a business partner entity
    /// </summary>
    public class Partner
    {
        public int Id { get; internal set; }
        public string FirstName { get; internal set; } = string.Empty;
        public string LastName { get; internal set; } = string.Empty;
        public string? Address { get; internal set; }
        public string PartnerNumber { get; internal set; } = string.Empty;
        public string? CroatianPIN { get; internal set; }
        public PartnerType PartnerType { get; internal set; }
        public DateTime CreatedAtUtc { get; internal set; }
        public string CreatedByUser { get; internal set; } = string.Empty;
        public bool IsForeign { get; internal set; }
        public string ExternalCode { get; internal set; } = string.Empty;
        public char Gender { get; internal set; }
        public List<Policy> Policies { get; private set; } = [];

        // Parameterless constructor for Dapper and EF hydration
        public Partner() { }

        public Partner(
            string firstName,
            string lastName,
            string partnerNumber,
            PartnerType partnerType,
            string createdByUser,
            string externalCode,
            char gender,
            string? address = null,
            string? croatianPin = null,
            bool isForeign = false)
        {
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            PartnerNumber = partnerNumber ?? throw new ArgumentNullException(nameof(partnerNumber));
            PartnerType = partnerType;
            CreatedByUser = createdByUser ?? throw new ArgumentNullException(nameof(createdByUser));
            ExternalCode = externalCode ?? throw new ArgumentNullException(nameof(externalCode));
            Gender = gender;
            Address = address;
            CroatianPIN = croatianPin;
            IsForeign = isForeign;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public string FullName => $"{FirstName} {LastName}";
        public bool IsSpecial => Policies.Count > 5 || Policies.Sum(p => p.Amount) > 5000;

        public void AddPolicy(Policy policy)
        {
            if (policy == null)
                throw new ArgumentNullException(nameof(policy));
            
            Policies.Add(policy);
        }
    }
}

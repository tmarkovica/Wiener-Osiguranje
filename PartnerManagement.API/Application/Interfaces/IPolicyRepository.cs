using PartnerManagement.API.Domain.Entities;

namespace PartnerManagement.API.Application.Interfaces
{
    public interface IPolicyRepository
    {
        Task<IEnumerable<Policy>> GetByPartnerIdAsync(int partnerId);
        Task AddAsync(Policy policy);
        Task<Dictionary<int, (int Count, decimal TotalAmount)>> GetPolicySummaryAsync();
    }
}

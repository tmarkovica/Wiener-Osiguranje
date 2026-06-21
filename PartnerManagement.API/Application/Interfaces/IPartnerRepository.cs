using PartnerManagement.API.Domain.Entities;

namespace PartnerManagement.API.Application.Interfaces
{
    /// <summary>
    /// Repository interface for Partner aggregate root
    /// </summary>
    public interface IPartnerRepository
    {
        Task<Partner?> GetByIdAsync(int id);
        Task<IEnumerable<Partner>> GetAllAsync();
        Task<Partner?> GetByExternalCodeAsync(string externalCode);
        Task<Partner?> GetByPartnerNumberAsync(string partnerNumber);
        Task AddAsync(Partner partner);
        Task UpdateAsync(Partner partner);
        Task DeleteAsync(int id);
    }
}

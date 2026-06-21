using PartnerManagement.API.Application.Interfaces;
using PartnerManagement.API.Application.Mapping;
using PartnerManagement.API.Domain.Entities;
using PartnerManagement.Shared.DTOs;

namespace PartnerManagement.API.Application.Services
{
    public class PartnerApplicationService
    {
        private readonly IPartnerRepository _partnerRepository;
        private readonly IPolicyRepository _policyRepository;

        public PartnerApplicationService(IPartnerRepository partnerRepository, IPolicyRepository policyRepository)
        {
            _partnerRepository = partnerRepository ?? throw new ArgumentNullException(nameof(partnerRepository));
            _policyRepository = policyRepository ?? throw new ArgumentNullException(nameof(policyRepository));
        }

        public async Task<PartnerDto?> GetPartnerByIdAsync(int id)
        {
            var partner = await _partnerRepository.GetByIdAsync(id);
            if (partner == null)
                return null;

            var summaries = await _policyRepository.GetPolicySummaryAsync();
            summaries.TryGetValue(id, out var summary);
            return DtoMapper.ToDto(partner, summary.Count, summary.TotalAmount);
        }

        public async Task<IEnumerable<PartnerDto>> GetAllPartnersAsync()
        {
            var partners = await _partnerRepository.GetAllAsync();
            var summaries = await _policyRepository.GetPolicySummaryAsync();
            return partners.Select(p =>
            {
                summaries.TryGetValue(p.Id, out var summary);
                return DtoMapper.ToDto(p, summary.Count, summary.TotalAmount);
            });
        }

        public async Task<PartnerDto?> GetPartnerByExternalCodeAsync(string externalCode)
        {
            var partner = await _partnerRepository.GetByExternalCodeAsync(externalCode);
            if (partner == null)
                return null;

            return DtoMapper.ToDto(partner);
        }

        public async Task<int> CreatePartnerAsync(CreatePartnerDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var partner = new Partner(
                dto.FirstName,
                dto.LastName,
                dto.PartnerNumber,
                (PartnerType)dto.PartnerTypeId,
                dto.CreatedByUser,
                dto.ExternalCode,
                dto.Gender[0],
                dto.Address,
                dto.CroatianPIN,
                dto.IsForeign);

            await _partnerRepository.AddAsync(partner);
            return partner.Id;
        }

        public async Task UpdatePartnerAsync(int id, CreatePartnerDto dto)
        {
            var partner = await _partnerRepository.GetByIdAsync(id);
            if (partner == null)
                throw new InvalidOperationException($"Partner with ID {id} not found.");

            await _partnerRepository.UpdateAsync(partner);
        }

        public async Task DeletePartnerAsync(int id)
        {
            var partner = await _partnerRepository.GetByIdAsync(id);
            if (partner == null)
                throw new InvalidOperationException($"Partner with ID {id} not found.");

            await _partnerRepository.DeleteAsync(id);
        }
    }
}

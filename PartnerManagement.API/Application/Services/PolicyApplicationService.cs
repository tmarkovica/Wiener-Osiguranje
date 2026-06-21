using PartnerManagement.API.Application.Interfaces;
using PartnerManagement.API.Application.Mapping;
using PartnerManagement.API.Domain.Entities;
using PartnerManagement.Shared.DTOs;

namespace PartnerManagement.API.Application.Services
{
    public class PolicyApplicationService
    {
        private readonly IPolicyRepository _policyRepository;

        public PolicyApplicationService(IPolicyRepository policyRepository)
        {
            _policyRepository = policyRepository ?? throw new ArgumentNullException(nameof(policyRepository));
        }

        public async Task<IEnumerable<PolicyDto>> GetPoliciesByPartnerIdAsync(int partnerId)
        {
            var policies = await _policyRepository.GetByPartnerIdAsync(partnerId);
            return policies.Select(p => DtoMapper.ToDto(p));
        }

        public async Task<int> CreatePolicyAsync(CreatePolicyDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var policy = new Policy(dto.PartnerId, dto.PolicyNumber, dto.Amount);
            await _policyRepository.AddAsync(policy);
            return policy.Id;
        }
    }
}

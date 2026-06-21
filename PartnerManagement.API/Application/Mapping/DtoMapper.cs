using PartnerManagement.API.Domain.Entities;
using PartnerManagement.Shared.DTOs;

namespace PartnerManagement.API.Application.Mapping
{
    public static class DtoMapper
    {
        public static PartnerDto ToDto(Partner partner, int policyCount = 0, decimal totalAmount = 0)
        {
            return new PartnerDto
            {
                Id = partner.Id,
                FirstName = partner.FirstName,
                LastName = partner.LastName,
                Address = partner.Address,
                PartnerNumber = partner.PartnerNumber,
                CroatianPIN = partner.CroatianPIN,
                PartnerTypeId = (int)partner.PartnerType,
                CreatedAtUtc = partner.CreatedAtUtc,
                CreatedByUser = partner.CreatedByUser,
                IsForeign = partner.IsForeign,
                ExternalCode = partner.ExternalCode,
                Gender = partner.Gender,
                PolicyCount = policyCount,
                TotalAmount = totalAmount
            };
        }

        public static PolicyDto ToDto(Policy policy)
        {
            return new PolicyDto
            {
                Id = policy.Id,
                PartnerId = policy.PartnerId,
                PolicyNumber = policy.PolicyNumber,
                Amount = policy.Amount,
                CreatedAtUtc = policy.CreatedAtUtc
            };
        }
    }
}

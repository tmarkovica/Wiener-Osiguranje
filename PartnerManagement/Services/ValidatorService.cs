namespace PartnerManagement.Services
{
    using PartnerManagement.Models;
    using PartnerManagement.Shared.DTOs;
    using System.Text.RegularExpressions;

    public class ValidatorService
    {
        public ValidationResult ValidatePartner(CreatePartnerDto partner)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(partner.FirstName))
                errors["FirstName"] = "First name is required";
            else if (partner.FirstName.Length < 2 || partner.FirstName.Length > 255)
                errors["FirstName"] = "First name must be between 2 and 255 characters";

            if (string.IsNullOrWhiteSpace(partner.LastName))
                errors["LastName"] = "Last name is required";
            else if (partner.LastName.Length < 2 || partner.LastName.Length > 255)
                errors["LastName"] = "Last name must be between 2 and 255 characters";

            if (!string.IsNullOrEmpty(partner.Address) && partner.Address.Length > 500)
                errors["Address"] = "Address cannot be longer than 500 characters";

            if (string.IsNullOrWhiteSpace(partner.PartnerNumber))
                errors["PartnerNumber"] = "Partner number is required";
            else if (!Regex.IsMatch(partner.PartnerNumber, @"^\d{20}$"))
                errors["PartnerNumber"] = "Partner number must be exactly 20 digits";

            if (!string.IsNullOrEmpty(partner.CroatianPIN) && !Regex.IsMatch(partner.CroatianPIN, @"^\d{11}$"))
                errors["CroatianPIN"] = "Croatian PIN must be 11 digits";

            if (partner.PartnerTypeId != 1 && partner.PartnerTypeId != 2)
                errors["PartnerTypeId"] = "Partner type must be Personal (1) or Legal (2)";

            if (string.IsNullOrWhiteSpace(partner.CreatedByUser))
                errors["CreatedByUser"] = "User is required";
            else if (partner.CreatedByUser.Length > 255 || !Regex.IsMatch(partner.CreatedByUser, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors["CreatedByUser"] = "Please enter a valid email address";

            if (string.IsNullOrWhiteSpace(partner.ExternalCode))
                errors["ExternalCode"] = "External code is required";
            else if (partner.ExternalCode.Length < 10 || partner.ExternalCode.Length > 20)
                errors["ExternalCode"] = "External code must be between 10 and 20 characters";

            if (string.IsNullOrWhiteSpace(partner.Gender) || (partner.Gender != "M" && partner.Gender != "F" && partner.Gender != "N"))
                errors["Gender"] = "Gender must be M (Male), F (Female), or N (Not specified)";

            if (errors.Count > 0)
                return ValidationResult.Failure(errors);

            return ValidationResult.Success();
        }

        public ValidationResult ValidatePolicy(CreatePolicyDto policy)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(policy.PolicyNumber))
                errors["PolicyNumber"] = "Policy number is required";
            else if (policy.PolicyNumber.Length < 10 || policy.PolicyNumber.Length > 15)
                errors["PolicyNumber"] = "Policy number must be between 10 and 15 characters";

            if (policy.Amount <= 0)
                errors["Amount"] = "Policy amount must be greater than 0";

            if (errors.Count > 0)
                return ValidationResult.Failure(errors);

            return ValidationResult.Success();
        }
    }
}

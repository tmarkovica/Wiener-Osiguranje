using Microsoft.AspNetCore.Mvc;
using PartnerManagement.Shared.DTOs;
using PartnerManagement.API.Application.Services;

namespace PartnerManagement.API.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoliciesController : ControllerBase
    {
        private readonly PolicyApplicationService _policyService;
        private readonly ILogger<PoliciesController> _logger;

        public PoliciesController(PolicyApplicationService policyService, ILogger<PoliciesController> logger)
        {
            _policyService = policyService ?? throw new ArgumentNullException(nameof(policyService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("partner/{partnerId}")]
        public async Task<ActionResult<IEnumerable<PolicyDto>>> GetPoliciesByPartnerId(int partnerId)
        {
            try
            {
                var policies = await _policyService.GetPoliciesByPartnerIdAsync(partnerId);
                return Ok(policies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving policies for partner {PartnerId}", partnerId);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving policies");
            }
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreatePolicy([FromBody] CreatePolicyDto createPolicyDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var policyId = await _policyService.CreatePolicyAsync(createPolicyDto);
                return Created($"/api/policies/{policyId}", policyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating policy");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating policy");
            }
        }
    }
}

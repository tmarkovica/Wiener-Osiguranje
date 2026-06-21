using Microsoft.AspNetCore.Mvc;
using PartnerManagement.Shared.DTOs;
using PartnerManagement.API.Application.Services;

namespace PartnerManagement.API.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartnersController : ControllerBase
    {
        private readonly PartnerApplicationService _partnerService;
        private readonly ILogger<PartnersController> _logger;

        public PartnersController(PartnerApplicationService partnerService, ILogger<PartnersController> logger)
        {
            _partnerService = partnerService ?? throw new ArgumentNullException(nameof(partnerService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get all partners
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PartnerDto>>> GetAllPartners()
        {
            try
            {
                var partners = await _partnerService.GetAllPartnersAsync();
                return Ok(partners);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving partners");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving partners");
            }
        }

        /// <summary>
        /// Get partner by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PartnerDto>> GetPartnerById(int id)
        {
            try
            {
                var partner = await _partnerService.GetPartnerByIdAsync(id);
                if (partner == null)
                    return NotFound($"Partner with ID {id} not found");

                return Ok(partner);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving partner with ID {id}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving partner");
            }
        }

        /// <summary>
        /// Get partner by external code
        /// </summary>
        [HttpGet("external/{externalCode}")]
        public async Task<ActionResult<PartnerDto>> GetPartnerByExternalCode(string externalCode)
        {
            try
            {
                var partner = await _partnerService.GetPartnerByExternalCodeAsync(externalCode);
                if (partner == null)
                    return NotFound($"Partner with external code {externalCode} not found");

                return Ok(partner);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving partner with external code {externalCode}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving partner");
            }
        }

        /// <summary>
        /// Create a new partner
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<int>> CreatePartner([FromBody] CreatePartnerDto createPartnerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var partnerId = await _partnerService.CreatePartnerAsync(createPartnerDto);
                return CreatedAtAction(nameof(GetPartnerById), new { id = partnerId }, partnerId);
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogWarning(ex, "Invalid partner data provided");
                return BadRequest("Invalid partner data");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating partner");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating partner");
            }
        }

        /// <summary>
        /// Update an existing partner
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePartner(int id, [FromBody] CreatePartnerDto updatePartnerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _partnerService.UpdatePartnerAsync(id, updatePartnerDto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, $"Partner with ID {id} not found");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating partner with ID {id}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error updating partner");
            }
        }

        /// <summary>
        /// Delete a partner
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePartner(int id)
        {
            try
            {
                await _partnerService.DeletePartnerAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, $"Partner with ID {id} not found");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting partner with ID {id}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting partner");
            }
        }
    }
}

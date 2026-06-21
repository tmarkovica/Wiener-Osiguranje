using PartnerManagement.Shared.DTOs;

namespace PartnerManagement.Services
{
    public class PartnerService
    {
        private readonly PartnerHttpClient _httpClient;
        private readonly ILogger<PartnerService> _logger;

        public PartnerService(PartnerHttpClient httpClient, ILogger<PartnerService> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<PartnerDto>> GetAllPartnersAsync()
        {
            try
            {
                return await _httpClient.GetAllPartnersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all partners");
                return [];
            }
        }

        public async Task<PartnerDto?> GetPartnerByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetPartnerByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting partner {Id}", id);
                return null;
            }
        }

        public async Task<int> CreatePartnerAsync(CreatePartnerDto dto)
        {
            try
            {
                return await _httpClient.CreatePartnerAsync(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating partner");
                throw;
            }
        }

        public async Task DeletePartnerAsync(int id)
        {
            try
            {
                await _httpClient.DeletePartnerAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting partner {Id}", id);
                throw;
            }
        }
    }
}

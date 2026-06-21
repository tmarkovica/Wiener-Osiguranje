using PartnerManagement.Shared.DTOs;
using System.Net.Http.Json;

namespace PartnerManagement.Services
{
    public class PartnerHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PartnerHttpClient> _logger;
        private readonly string _apiBaseUrl;

        public PartnerHttpClient(HttpClient httpClient, ILogger<PartnerHttpClient> logger, string apiBaseUrl)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _apiBaseUrl = apiBaseUrl ?? throw new ArgumentNullException(nameof(apiBaseUrl));
        }

        public async Task<List<PartnerDto>> GetAllPartnersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/partners");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API returned status {StatusCode}", response.StatusCode);
                    return [];
                }

                var partners = await response.Content.ReadFromJsonAsync<List<PartnerDto>>();
                return partners ?? [];
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching partners from API");
                return [];
            }
        }

        public async Task<PartnerDto?> GetPartnerByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/partners/{id}");
                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<PartnerDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching partner");
                return null;
            }
        }

        public async Task<int> CreatePartnerAsync(CreatePartnerDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/api/partners", dto);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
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
                var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/api/partners/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting partner");
                throw;
            }
        }
    }
}

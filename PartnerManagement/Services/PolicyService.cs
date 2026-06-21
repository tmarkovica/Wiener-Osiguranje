using PartnerManagement.Shared.DTOs;
using System.Net.Http.Json;

namespace PartnerManagement.Services
{
    public class PolicyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PolicyService> _logger;
        private readonly string _apiBaseUrl;

        public PolicyService(HttpClient httpClient, ILogger<PolicyService> logger, string apiBaseUrl)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _apiBaseUrl = apiBaseUrl ?? throw new ArgumentNullException(nameof(apiBaseUrl));
        }

        public async Task<List<PolicyDto>> GetPoliciesByPartnerIdAsync(int partnerId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/policies/partner/{partnerId}");
                if (!response.IsSuccessStatusCode)
                    return [];

                var policies = await response.Content.ReadFromJsonAsync<List<PolicyDto>>();
                return policies ?? [];
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching policies for partner {PartnerId}", partnerId);
                return [];
            }
        }

        public async Task<int> CreatePolicyAsync(CreatePolicyDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/api/policies", dto);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating policy");
                throw;
            }
        }
    }
}

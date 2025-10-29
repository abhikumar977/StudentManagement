using Newtonsoft.Json;
using StudentManagement.Entity;

namespace StudentManagement.UI.Services
{
    public interface IAuthService
    {
        Task<APIResponse<LoginResponse>?> LoginAsync(LoginRequest request);
    }
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AuthService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ApiSettings:BaseUrl"];
        }

        public async Task<APIResponse<LoginResponse>?> LoginAsync(LoginRequest request)
        {
            var url = $"{_baseUrl}/api/auth/login";
            var response = await _httpClient.PostAsJsonAsync(url, request);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            var apiResponseJson = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<APIResponse<LoginResponse>>(apiResponseJson);
        }
    }
}

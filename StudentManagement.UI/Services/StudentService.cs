using Newtonsoft.Json;
using StudentManagement.Entity;
using System.Net.Http.Headers;

namespace StudentManagement.UI.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponse>> GetAllStudentsAsync();
        Task<StudentResponse> GetStudentByIdAsync(int id);
        Task<ResponseMessage> InsertStudentAsync(StudentRequestsEntity request);
        Task<ResponseMessage> UpdateStudentAsync(StudentRequestsEntity request);
        Task<ResponseMessage> DeleteStudentAsync(int id);
    }

    public class StudentService : IStudentService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StudentService(HttpClient httpClient, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ApiSettings:BaseUrl"];
            _httpContextAccessor = httpContextAccessor;
        }

        // ✅ Common helper to attach token
        private void AttachJwtToken()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ✅ Get all students
        public async Task<IEnumerable<StudentResponse>> GetAllStudentsAsync()
        {
            AttachJwtToken();
            var url = $"{_baseUrl}/api/student/list";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<IEnumerable<StudentResponse>>>();
            return apiResponse?.Result ?? new List<StudentResponse>();
        }

        // ✅ Get student by ID
        public async Task<StudentResponse?> GetStudentByIdAsync(int id)
        {
            AttachJwtToken();
            var url = $"{_baseUrl}/api/student/{id}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<StudentResponse>>();
            return apiResponse?.Result;
        }

        // ✅ Insert student
        public async Task<ResponseMessage?> InsertStudentAsync(StudentRequestsEntity request)
        {
            AttachJwtToken();
            var url = $"{_baseUrl}/api/Student/insert";

            using var formData = new MultipartFormDataContent();

            formData.Add(new StringContent(request.StudentName ?? ""), "StudentName");
            formData.Add(new StringContent(request.Age.ToString()), "Age");
            formData.Add(new StringContent(request.Address ?? ""), "Address");
            formData.Add(new StringContent(request.StateId.ToString()), "StateId");
            formData.Add(new StringContent(request.PhoneNumber ?? ""), "PhoneNumber");
            formData.Add(new StringContent(request.Subjects ?? ""), "Subjects");

            if (request.Photo != null)
            {
                var streamContent = new StreamContent(request.Photo.OpenReadStream());
                formData.Add(streamContent, "Photo", request.Photo.FileName);
            }

            var response = await _httpClient.PostAsync(url, formData);
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<ResponseMessage>>();
            return apiResponse?.Result;
        }

        // ✅ Update student
        public async Task<ResponseMessage> UpdateStudentAsync(StudentRequestsEntity request)
        {
            AttachJwtToken();
            var url = $"{_baseUrl}/api/Student/update";

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(url, content);
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<ResponseMessage>>();
            return apiResponse?.Result ?? new ResponseMessage { Message = "No response from server." };
        }

        // ✅ Delete student
        public async Task<ResponseMessage?> DeleteStudentAsync(int id)
        {
            AttachJwtToken();
            var url = $"{_baseUrl}/api/Student/delete/{id}";

            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<ResponseMessage>>();
            return apiResponse?.Result ?? new ResponseMessage { Message = "No response from server." };
        }
    }
}

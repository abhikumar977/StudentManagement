using Newtonsoft.Json;
using StudentManagement.Entity;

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

        public StudentService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ApiSettings:BaseUrl"];
        }
        public async Task<IEnumerable<StudentResponse>> GetAllStudentsAsync()
        {
            var url = $"{_baseUrl}/api/student/list";
            var response = await _httpClient.GetFromJsonAsync<APIResponse<IEnumerable<StudentResponse>>>(url);
            return response.Result;
        }
        public async Task<StudentResponse?> GetStudentByIdAsync(int id)
        {
            var url = $"{_baseUrl}/api/student/{id}";
            var response = await _httpClient.GetFromJsonAsync<APIResponse<StudentResponse>>(url);
            return response.Result;
        }
        public async Task<ResponseMessage?> InsertStudentAsync(StudentRequestsEntity request)
        {
            var url = $"{_baseUrl}/api/Student/insert";

            using var formData = new MultipartFormDataContent();

            // Add string fields
            formData.Add(new StringContent(request.StudentName ?? ""), "StudentName");
            formData.Add(new StringContent(request.Age.ToString()), "Age");
            formData.Add(new StringContent(request.Address ?? ""), "Address");
            formData.Add(new StringContent(request.StateId.ToString()), "StateId");
            formData.Add(new StringContent(request.PhoneNumber ?? ""), "PhoneNumber");
            formData.Add(new StringContent(request.Subjects ?? ""), "Subjects");

            // Add file if exists
            if (request.Photo != null)
            {
                var streamContent = new StreamContent(request.Photo.OpenReadStream());
                formData.Add(streamContent, "Photo", request.Photo.FileName);
            }

            var response = await _httpClient.PostAsync(url, formData);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {response.StatusCode} - {errorContent}");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<ResponseMessage>>();
            return apiResponse?.Result;
        }


        public async Task<ResponseMessage> UpdateStudentAsync(StudentRequestsEntity request)
        {
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/api/Student/UpdateStudent", content);
            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ResponseMessage>(responseJson);
        }
        public async Task<ResponseMessage?> DeleteStudentAsync(int id)
        {
            var url = $"{_baseUrl}/api/Student/delete/{id}";

            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
                return new ResponseMessage { Message = "Failed to delete student." };

            var apiResponse = await response.Content.ReadFromJsonAsync<APIResponse<ResponseMessage>>();

            return apiResponse?.Result ?? new ResponseMessage { Message = "No response from server." };
        }

    }
}

using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MentorMatchWPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7000/api/"; // ← ЗАМЕНИТЕ НА ВАШ URL

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(BaseUrl);
        }

        // Регистрация студента
        public async Task<ApiResponse<RegisterStudentResponse>> RegisterStudentAsync(RegisterStudentRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("auth/register/student", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new ApiResponse<RegisterStudentResponse>(false, error, null);
                }

                var result = await response.Content.ReadFromJsonAsync<RegisterStudentResponse>();
                return new ApiResponse<RegisterStudentResponse>(true, null, result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RegisterStudentResponse>(false, ex.Message, null);
            }
        }

        // Регистрация ментора
        public async Task<ApiResponse<RegisterCoachResponse>> RegisterCoachAsync(RegisterCoachRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("auth/register/coach", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new ApiResponse<RegisterCoachResponse>(false, error, null);
                }

                var result = await response.Content.ReadFromJsonAsync<RegisterCoachResponse>();
                return new ApiResponse<RegisterCoachResponse>(true, null, result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RegisterCoachResponse>(false, ex.Message, null);
            }
        }

        // Метод для входа (если нужен)
        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("auth/login", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new ApiResponse<LoginResponse>(false, error, null);
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                return new ApiResponse<LoginResponse>(true, null, result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<LoginResponse>(false, ex.Message, null);
            }
        }
    }

    // Общий ответ API
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public T Data { get; set; }

        public ApiResponse(bool success, string error, T data)
        {
            IsSuccess = success;
            ErrorMessage = error;
            Data = data;
        }
    }

    // Модели запросов и ответов

    public class RegisterStudentRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public int Year { get; set; }
    }

    public class RegisterStudentResponse
    {
        public bool status { get; set; }
        public string message { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public int studentId { get; set; }
    }

    public class RegisterCoachRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Group { get; set; } = string.Empty;
        public int DirectionId { get; set; }
    }

    public class RegisterCoachResponse
    {
        public bool status { get; set; }
        public string message { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int coachId { get; set; }
    }

    // Модели для входа
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool status { get; set; }
        public string message { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
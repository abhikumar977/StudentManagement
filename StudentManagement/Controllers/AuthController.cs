using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Entity;
using StudentManagement.Repository;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthController(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<APIResponse<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    return new APIResponse<LoginResponse>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Message = "Username and password are required",
                        Result = null
                    };
                }

                var user = await _userRepository.AuthenticateAsync(request.Username, request.Password);
                if (user == null)
                {
                    return new APIResponse<LoginResponse>
                    {
                        StatusCode = HttpStatusCode.Unauthorized,
                        Message = "Invalid Username or Password",
                        Result = null
                    };
                }

                var token = GenerateJwtToken(user);
                var loginResponse = new LoginResponse { Token = token, Message = "Login successful" };

                return new APIResponse<LoginResponse>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Login successful",
                    Result = loginResponse
                };
            }
            catch (Exception ex)
            {
                return new APIResponse<LoginResponse>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = ex.Message,
                    Result = null
                };
            }
        }

        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "your-secret-key-min-32-chars-long"));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

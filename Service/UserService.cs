
using Employee.Models;
using Employee.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Employee.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(
            IUserRepository userRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        // REGISTER USER
        public async Task<int> RegisterUserAsync(RegisterRequest request)
        {
            try
            {
                // Check existing email
                var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);

                if (existingUser != null)
                {
                    throw new Exception("Email already registered.");
                }

                // Password encryption
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // Create User
                UserModel user = new UserModel
                {
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    Role = "Employee",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now
                };

                // Create Employee
                EmployeeModel employee = new EmployeeModel
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    MobileNumber = request.MobileNumber,
                    Gender = request.Gender,
                    Department = request.Department,
                    Salary = request.Salary
                };

                // Save User and Employee
                return await _userRepository.RegisterUserAsync(user, employee);
            }
            catch
            {
                throw;
            }
        }

        // LOGIN USER
        public async Task<string?> LoginUserAsync(LoginRequest request)
        {
            try
            {
                // Find user by email
                var user = await _userRepository.GetUserByEmailAsync(request.Email);

                if (user == null || user.IsDeleted || !user.IsActive)
                {
                    throw new Exception("Invalid email or password.");
                }

                // Check password
                bool isValid = BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash
                );

                if (!isValid)
                {
                    throw new Exception("Invalid email or password.");
                }

                // Get JWT settings
                string jwtKey = _configuration["Jwt:Key"]!;
                string issuer = _configuration["Jwt:Issuer"]!;
                string audience = _configuration["Jwt:Audience"]!;

                // Create security key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                );

                // Create credentials
                var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

                // Create claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                // Generate JWT token
                var token = new JwtSecurityToken(
                    issuer,
                    audience,
                    claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: credentials
                );

                // Return token
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch
            {
                throw;
            }
        }
    }
}

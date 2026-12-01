using Employee.Models;

namespace Employee.Service
{
    public interface IUserService
    {
        Task<int>RegisterUserAsync(RegisterRequest request);
        Task<string> LoginUserAsync(LoginRequest request);
    }
}

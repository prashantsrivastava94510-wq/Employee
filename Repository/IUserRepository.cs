using Employee.Models;

namespace Employee.Repository
{
    public interface IUserRepository
    {
        Task<UserModel?> GetUserByEmailAsync(string Email);
        Task<int> RegisterUserAsync(UserModel user, EmployeeModel employee);

    }
}

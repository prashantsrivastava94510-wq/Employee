using Employee.Models;

namespace Employee.Repository
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeModel>> GetAllEmployeesAsync();
        Task<EmployeeModel?> GetEmployeesByIdAsync(int EmployeeId);
        Task<int> AddEmployeeByIdAsync(EmployeeModel employee);
        Task<int> UpdateEmployeeByIdAsync(EmployeeModel employee);
        Task<int> DeleteEmployeeByIdAsync(int employeeId);
        Task GetUserByEmailAsync(string email);
        Task AddEmployeeWithUserAsync(EmployeeModel employee, UserModel user);
    }
}

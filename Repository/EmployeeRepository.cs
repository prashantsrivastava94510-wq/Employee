
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Employee.Models;
using Employee.Service;
using EmployeeManagementSystem.DBHelperService;
using Microsoft.Extensions.Configuration;

namespace Employee.Repository
{
    public class EmployeeRepository : DbHelper, IEmployeeRepository
    {
        public EmployeeRepository(IConfiguration configuration)
            : base(configuration)
        {
        }

        // Get All Employees
        public async Task<IEnumerable<EmployeeModel>> GetAllEmployeesAsync()
        {
            try
            {
                var employees = await QueryAsync<EmployeeModel>(
                    "sp_GetAllEmployees",
                    null,
                    CommandType.StoredProcedure);

                return employees;
            }
            catch
            {
                throw;
            }
        }

        // Get Employee By EmployeeId
        public async Task<EmployeeModel?> GetEmployeesByIdAsync(int employeeId)
        {
            try
            {
                var employee = await QuerySingleAsync<EmployeeModel>(
                    "sp_GetEmployeeById",
                    new { EmployeeId = employeeId },
                    CommandType.StoredProcedure);

                return employee;
            }
            catch
            {
                throw;
            }
        }

        // Get User By Email
        public async Task<UserModel?> GetUserByEmailAsync(string email)
        {
            try
            {
                var user = await QuerySingleAsync<UserModel>(
                    "sp_GetUserByEmail",
                    new { Email = email },
                    CommandType.StoredProcedure);

                return user;
            }
            catch
            {
                throw;
            }
        }

        // Add Employee With User Account
        public async Task<int> AddEmployeeWithUserAsync(
            EmployeeModel employee, UserModel user)
        {
            try
            {
                var result = await QuerySingleAsync<int>(
                    "sp_AddEmployeeWithUser",
                    new
                    {
                        user.Email,
                        user.PasswordHash,
                        user.Role,
                        user.IsActive,
                        user.IsDeleted,
                        user.CreatedAt,
                        employee.FirstName,
                        employee.LastName,
                        employee.MobileNumber,
                        employee.Gender,
                        employee.Department,
                        employee.Salary
                    },
                    CommandType.StoredProcedure);

                return result;
            }
            catch
            {
                throw;
            }
        }

        // Add Employee
        public async Task<int> AddEmployeeByIdAsync(EmployeeModel employee)
        {
            try
            {
                var result = await QuerySingleAsync<int>(
                    "sp_AddEmployee",
                    employee,
                    CommandType.StoredProcedure);

                return result;
            }
            catch
            {
                throw;
            }
        }

        // Update Employee
        public async Task<int> UpdateEmployeeByIdAsync(EmployeeModel employee)
        {
            try
            {
                var result = await QuerySingleAsync<int>(
                    "sp_UpdateEmployee",
                    employee,
                    CommandType.StoredProcedure);

                return result;
            }
            catch
            {
                throw;
            }
        }

        // Delete Employee
        public async Task<int> DeleteEmployeeByIdAsync(int employeeId)
        {
            try
            {
                var result = await QuerySingleAsync<int>(
                    "sp_DeleteEmployee",
                    new { EmployeeId = employeeId },
                    CommandType.StoredProcedure);

                return result;
            }
            catch
            {
                throw;
            }
        }

        Task IEmployeeRepository.GetUserByEmailAsync(string email)
        {
            return GetUserByEmailAsync(email);
        }

        Task IEmployeeRepository.AddEmployeeWithUserAsync(EmployeeModel employee, UserModel user)
        {
            return AddEmployeeWithUserAsync(employee, user);
        }
    }
}


using Employee.Models;
using EmployeeManagementSystem.DBHelperService;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Employee.Repository
{
    public class UserRepository : DbHelper, IUserRepository
    {
        public UserRepository(IConfiguration configuration) : base(configuration)
        {
        }

       
        public async Task<UserModel?> GetUserByEmailAsync(string email)
        {
            try
            {
                var user = await QuerySingleAsync<UserModel>(
                    "sp_GetUserByEmail",
                    new
                    {
                        Email = email
                    },
                    CommandType.StoredProcedure
                );

                return user;
            }
            catch
            {
                throw;
            }
        }

        // ---------- Register User ----------
        public async Task<int> RegisterUserAsync(UserModel user, EmployeeModel employee)
        {
            try
            {
                var result = await QuerySingleAsync<int>(
                    "sp_RegisterUser",
                    new
                    {
                        user.Email,
                        user.PasswordHash,
                        employee.FirstName,
                        employee.LastName,
                        employee.MobileNumber,
                        employee.Gender,
                        employee.Department,
                        employee.Salary
                    },
                    CommandType.StoredProcedure
                );

                return result;
            }
            catch
            {
                throw;
            }
        }
    }
}

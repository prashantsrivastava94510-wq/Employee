
using Employee.Models;
using Employee.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // GET: Employee/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var employees = await _employeeRepository.GetAllEmployeesAsync();

                return View(employees);
            }
            catch
            {
                throw;
            }
        }

        // GET: Employee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployeesByIdAsync(id);

                if (employee == null)
                {
                    return NotFound();
                }

                return View(employee);
            }
            catch
            {
                throw;
            }
        }

        // GET: Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new RegisterRequest());
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(request);
                }

                // Check Existing Email
               

                // Hash Password
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                UserModel user = new UserModel
                {
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    Role = "Employee",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now
                };

                EmployeeModel employee = new EmployeeModel
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    MobileNumber = request.MobileNumber,
                    Gender = request.Gender,
                    Department = request.Department,
                    Salary = request.Salary
                };

                await _employeeRepository.AddEmployeeWithUserAsync(employee, user);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(request);
            }
        }

        // GET: Employee/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployeesByIdAsync(id);

                if (employee == null)
                {
                    return NotFound();
                }

                return View(employee);
            }
            catch
            {
                throw;
            }
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeModel employee)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(employee);
                }

                var existingEmployee = await _employeeRepository.GetEmployeesByIdAsync(employee.EmployeeId);

                if (existingEmployee == null)
                {
                    return NotFound();
                }

                await _employeeRepository.UpdateEmployeeByIdAsync(employee);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(employee);
            }
        }

        // POST: Employee/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                

                await _employeeRepository.DeleteEmployeeByIdAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}

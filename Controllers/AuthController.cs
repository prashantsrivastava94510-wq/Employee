
using Employee.Models;
using Employee.Service;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Employee.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Auth
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Login));
        }

        // GET: Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(request);
                }

                var result = await _userService.RegisterUserAsync(request);

                TempData["Success"] = "Registration successful. Please login.";

                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(request);
            }
        }

        // GET: Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(request);
                }

                var token = await _userService.LoginUserAsync(request);

                if (string.IsNullOrEmpty(token))
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(request);
                }

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                var role = jwtToken.Claims
                    .FirstOrDefault(c =>
                        c.Type == ClaimTypes.Role ||
                        c.Type == "role" ||
                        c.Type == "roles")?.Value;

                if (string.IsNullOrEmpty(role))
                {
                    ModelState.AddModelError("", "User role not found.");
                    return View(request);
                }

                if (role != "Admin" && role != "Employee")
                {
                    ModelState.AddModelError("", "Invalid user role.");
                    return View(request);
                }

                Response.Cookies.Append(
                    "EmployeeAuthToken",
                    token,
                    new CookieOptions
                    {




                        HttpOnly = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.Now.AddHours(2)
                    }
                );

                if (role == "Admin")
                {
                    return RedirectToAction("AdminDashboard", "Home");
                }

                return RedirectToAction("EmployeeDashboard", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(request);
            }
        }

        // GET: Auth/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("EmployeeAuthToken");

            return RedirectToAction(nameof(Login));
        }
    }
}

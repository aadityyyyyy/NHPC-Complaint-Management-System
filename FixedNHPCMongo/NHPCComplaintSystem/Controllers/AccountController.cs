using Microsoft.AspNetCore.Mvc;
using NHPCComplaintSystem.Models;
using NHPCComplaintSystem.Services;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace NHPCComplaintSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _userService.Authenticate(email, password);
            if (user == null)
            {
                TempData["Error"] = "Invalid email or password";
                return View();
            }

            if (user.Role == UserRole.Admin && !user.IsApproved)
            {
                TempData["Error"] = "Admin not approved yet by SuperAdmin";
                return View();
            }

            // Set session
            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            // Redirect based on role
            return user.Role switch
            {
                UserRole.User => RedirectToAction("Dashboard", "User"),
                UserRole.Admin => RedirectToAction("Dashboard", "Admin"),
                UserRole.SuperAdmin => RedirectToAction("Dashboard", "SuperAdmin"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
       



        // POST: Register
        [HttpPost]
        public async Task<IActionResult> Register(string username, string email, string password, string confirmPassword, string role = "User")
        {
            // Check if passwords match
            if (password != confirmPassword)
            {
                TempData["Error"] = "Passwords do not match";
                return View();
            }

            // Check if email already exists
            var existingUser = await _userService.GetByEmail(email);
            if (existingUser != null)
            {
                TempData["Error"] = "Email already registered";
                return View();
            }

            // Determine role
            UserRole selectedRole = role.ToLower() == "admin" ? UserRole.Admin : UserRole.User;

            // Create user
            var user = new User
            {
                Username = username,
                Email = email,
                Role = selectedRole,
                IsApproved = selectedRole == UserRole.User // Users auto-approved, Admin requires SuperAdmin approval
            };

            // Save user in DB with hashed password
            await _userService.Create(user, password);

            TempData["Success"] = selectedRole == UserRole.User
                ? "Account created successfully! Please login."
                : "Admin registration submitted. Awaiting SuperAdmin approval.";

            return RedirectToAction("Login");
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace SmartBloodBank.Controllers
{
    public class AccountController : Controller
    {

        private readonly SmartBloodBankDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public AccountController(SmartBloodBankDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        // REGISTER PAGE
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            User user = new User
            {
                FullName = model.FullName,
                Username = model.Username,
                Email = model.Email,
                Role = "Staff"
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {

            if (!ModelState.IsValid)
                return View(model);

            var user = _context.Users
                .FirstOrDefault(u => u.Username == model.Username);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Username or Password");
                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid Username or Password");
                return View(model);
            }

            HttpContext.Session.SetString("Username", user.Username);

            return RedirectToAction("Index", "Home");
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

    }
}
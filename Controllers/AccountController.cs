
using KTMRoomRental.Data;
using KTMRoomRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace KTMRoomRental.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Register()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(ApplicationUser user)
        {
            if (ModelState.IsValid)
            {
                
                if (string.IsNullOrEmpty(user.Role))
                {
                    ModelState.AddModelError("", "Please select a role.");
                    return View(user);
                }

                
                if (_context.ApplicationUsers.Any(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("", "Email already exists!");
                    return View(user);
                }

                _context.ApplicationUsers.Add(user);
                _context.SaveChanges();

                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            return View(user);
        }

       
        public IActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email and password are required.");
                return View();
            }

            var user = _context.ApplicationUsers
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                
                HttpContext.Session.SetInt32("UserId", user.ApplicationUserId);
                HttpContext.Session.SetString("UserRole", user.Role ?? "");
                HttpContext.Session.SetString("UserName", user.Name ?? "User");

                
                return user.Role switch
                {
                    "Admin" => RedirectToAction("Index", "Admin"),
                    "Landlord" => RedirectToAction("Index", "Landlord"),
                    _ => RedirectToAction("Index", "Tenant")
                };
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View();
        }

       
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using ITHEA3_Deliverable_3.Models;
using ITHEA3_Deliverable_3.Services;
using Microsoft.AspNetCore.Http;

namespace ITHEA3_Deliverable_3.Controllers
{
    public class AuthController : Controller
    {
        private readonly AdminUserService _adminUserService;

        public AuthController(AdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        public IActionResult Login()
        {
          return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(AdminUser user)
        {
            if (_adminUserService.Validate(user))
            {
               HttpContext.Session.SetString("admin", user.Username);
                return RedirectToAction("Index", "Employee");
            }
            ModelState.AddModelError("", "Invalid login attempt");
             return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(AdminUser user)
        {
            if (_adminUserService.Register(user))
            {
                HttpContext.Session.SetString("admin", user.Username);
                return RedirectToAction("Index", "Employee");
            }

            ModelState.AddModelError("", "Registration failed (username may already exist).");
            return View();
        }

        public IActionResult Logout()
        {
           HttpContext.Session.Remove("admin");
            return RedirectToAction("Login");
        }
    }
}

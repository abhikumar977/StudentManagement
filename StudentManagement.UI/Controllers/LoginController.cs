using Microsoft.AspNetCore.Mvc;
using StudentManagement.Entity;
using StudentManagement.UI.Services;

namespace StudentManagement.UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthService _authService;

        public LoginController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // 🔹 Redirect if already logged in
            if (HttpContext.Session.GetString("JwtToken") != null)
            {
                return RedirectToAction("Index", "StudentUI");
            }

            return View(new LoginRequest());
        }

        [HttpPost]
        public async Task<IActionResult> Authenticate(LoginRequest model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var apiResponse = await _authService.LoginAsync(model);

            if (apiResponse == null || apiResponse.Result == null || string.IsNullOrEmpty(apiResponse.Result.Token))
            {
                ModelState.AddModelError("", apiResponse?.Message ?? "Invalid username or password.");
                return View("Index", model);
            }

            // ✅ Save JWT token in session
            HttpContext.Session.SetString("JwtToken", apiResponse.Result.Token);

            // Optionally save username
            HttpContext.Session.SetString("Username", model.Username);

            // 🔹 Redirect to main Student UI page
            return RedirectToAction("Index", "StudentUI");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            // ✅ Clear session on logout
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}

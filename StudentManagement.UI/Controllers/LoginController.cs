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

        public IActionResult Login()
        {
            // Check session for token
            if (HttpContext.Session.GetString("JwtToken") != null)
            {
                return RedirectToAction("Index", "Home");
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
                ModelState.AddModelError("", apiResponse?.Message ?? "Invalid Username or Password.");
                return View("Index", model);
            }

            HttpContext.Session.SetString("JwtToken", apiResponse.Result.Token);

            return RedirectToAction("Index", "StudentUI"); 
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}

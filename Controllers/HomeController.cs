using Microsoft.AspNetCore.Mvc;
using AuthenticationAPI.ViewModels;
using AuthenticationAPI.Services;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using AuthenticationAPI.Dtos;

namespace AuthenticationAPI.Controllers
{
    public class HomeController
        (IUserService userService, 
        ITokenService tokenService, 
        ILogger<HomeController> logger) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                return role == "Administrator" 
                    ? RedirectToAction("Index", "UserManagement") 
                    : RedirectToAction("Welcome");
            }

            return View(new HomeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([Bind(Prefix = "LoginModel")] LoginViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Index", new HomeViewModel { LoginModel = model });
                }

                var user = await userService.AuthenticateAsync(model.Username, model.Password);
                if (user == null)
                {
                    ModelState.AddModelError("LoginModel.Password", "Invalid username or password");
                    return View("Index", new HomeViewModel { LoginModel = model });
                }

                // Create the claims for this user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.RoleName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    authProperties);

                logger.LogInformation("User {Username} logged in successfully", user.Username);

                // Redirect based on role
                return user.RoleName == "Administrator"
                    ? RedirectToAction("Index", "UserManagement")
                    : RedirectToAction("Welcome");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during login for user {Username}", model.Username);
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
                return View("Index", new HomeViewModel { LoginModel = model });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind(Prefix = "RegisterModel")] RegisterViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Index", new HomeViewModel { RegisterModel = model });
                }

                var dto = new UserCreateDto
                {
                    Username = model.Username,
                    Password = model.Password,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    RoleId = 1, // Basic user role
                    CreatedBy = model.Username // Set CreatedBy to the registering user's username
                };

                var user = await userService.CreateUserAsync(dto);
                logger.LogInformation("User {Username} self-registered", model.Username);

                // Create claims and sign in the user
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Name, user.Username),
                    new(ClaimTypes.Role, user.RoleName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    authProperties);

                return RedirectToAction("Welcome");
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning(ex, "Registration failed for username {Username}", model.Username);
                ModelState.AddModelError("RegisterModel.Username", "Username already exists");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during registration for user {Username}", model.Username);
                ModelState.AddModelError("", "An error occurred during registration. Please try again.");
            }

            return View("Index", new HomeViewModel { RegisterModel = model });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        public IActionResult Welcome()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
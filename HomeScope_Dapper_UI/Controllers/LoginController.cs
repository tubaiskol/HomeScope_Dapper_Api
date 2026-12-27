using System.Globalization;
using System.Net;
using System.Security.Claims;
using HomeScope_Dapper_UI.DTOs.AuthDTOs;
using HomeScope_Dapper_UI.Models.Auth;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class LoginController(AdminApiClient apiClient) : Controller
    {
        [AllowAnonymous]
        [HttpGet("/Login")]
        public IActionResult Index(string? returnUrl)
            => LoginPage("Member", returnUrl);

        [AllowAnonymous]
        [HttpGet("/Admin/Login")]
        public IActionResult Admin(string? returnUrl) => LoginPage("Admin", returnUrl);

        [AllowAnonymous]
        [HttpGet("/EstateAgent/Login")]
        public IActionResult Agent(string? returnUrl) => LoginPage("Agent", returnUrl);

        [AllowAnonymous]
        [HttpPost("/Login")]
        public Task<IActionResult> Index(LoginViewModel model, CancellationToken cancellationToken)
            => SignInForPortal(model, "Member", cancellationToken);

        [AllowAnonymous]
        [HttpPost("/Admin/Login")]
        public Task<IActionResult> Admin(LoginViewModel model, CancellationToken cancellationToken)
            => SignInForPortal(model, "Admin", cancellationToken);

        [AllowAnonymous]
        [HttpPost("/EstateAgent/Login")]
        public Task<IActionResult> Agent(LoginViewModel model, CancellationToken cancellationToken)
            => SignInForPortal(model, "Agent", cancellationToken);

        private IActionResult LoginPage(string role, string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole(role))
                return RoleLandingPage(role);
            return View("Index", new LoginViewModel
            {
                PortalRole = role,
                ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null
            });
        }

        private IActionResult RoleLandingPage(string role) => role switch
        {
            "Admin" => RedirectToAction("Index", "Dashboard", new { area = "" }),
            "Agent" => RedirectToAction("Index", "AgentDashboard", new { area = "EstateAgent" }),
            "Member" => RedirectToAction("Index", "Default", new { area = "" }),
            _ => Forbid()
        };

        private async Task<IActionResult> SignInForPortal(LoginViewModel model, string requiredRole, CancellationToken cancellationToken)
        {
            model.PortalRole = requiredRole;
            if (ModelState.IsValid)
            {
                var response = await apiClient.PostResultAsync<LoginTokenDto>("Login/login",
                    new { model.Username, model.Password }, cancellationToken);
                if (response.Value is { } token && token.UserId > 0 && !string.IsNullOrEmpty(token.Token)
                    && token.ExpireDate > DateTimeOffset.UtcNow && (token.Role is "Admin" or "Agent" or "Member"))
                {
                    if (token.Role != requiredRole)
                    {
                        Response.StatusCode = StatusCodes.Status403Forbidden;
                        ModelState.AddModelError(string.Empty, $"This account does not have access to the {requiredRole} sign-in area.");
                        model.Password = string.Empty;
                        ModelState.SetModelValue(nameof(model.Password), string.Empty, string.Empty);
                        return View("Index", model);
                    }
                    var claims = new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, token.UserId.ToString(CultureInfo.InvariantCulture)),
                        new Claim(ClaimTypes.Name, token.UserName),
                        new Claim(ClaimTypes.Role, token.Role)
                    };
                    var properties = new AuthenticationProperties { ExpiresUtc = token.ExpireDate, IsPersistent = false };
                    properties.StoreTokens([new AuthenticationToken { Name = "access_token", Value = token.Token }]);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)), properties);
                    if (token.Role == "Member"
                        && !string.IsNullOrWhiteSpace(model.ReturnUrl)
                        && Url.IsLocalUrl(model.ReturnUrl)
                        && !model.ReturnUrl.StartsWith("/Login", StringComparison.OrdinalIgnoreCase)
                        && !model.ReturnUrl.StartsWith("/Register", StringComparison.OrdinalIgnoreCase))
                    {
                        return LocalRedirect(model.ReturnUrl);
                    }
                    return RoleLandingPage(token.Role);
                }

                ModelState.AddModelError(string.Empty, response.StatusCode == HttpStatusCode.Unauthorized
                    ? "Username or password is incorrect."
                    : response.ErrorMessage ?? "Sign in could not be completed. Try again.");
            }

            model.Password = string.Empty;
            ModelState.SetModelValue(nameof(model.Password), string.Empty, string.Empty);
            return View("Index", model);
        }

        [AllowAnonymous]
        [HttpGet("/Register")]
        public IActionResult Register() => User.IsInRole("Admin") || User.IsInRole("Agent")
            ? Forbid() : View(new RegisterViewModel());

        [AllowAnonymous]
        [HttpPost("/Register")]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Agent")) return Forbid();
            if (ModelState.IsValid)
            {
                var response = await apiClient.SendAsync(HttpMethod.Post, "Login/register", cancellationToken,
                    new { model.Name, model.Username, model.Email, model.Password });
                if (response.IsSuccess)
                {
                    TempData["RegistrationSuccess"] = "Your account has been created. Sign in to continue.";
                    return RedirectToAction(nameof(Index));
                }

                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(nameof(model.Username), "This username is already taken.");
                }
                else
                {
                    response.AddErrorsTo(ModelState);
                }
            }

            model.Password = string.Empty;
            model.ConfirmPassword = string.Empty;
            ModelState.SetModelValue(nameof(model.Password), string.Empty, string.Empty);
            ModelState.SetModelValue(nameof(model.ConfirmPassword), string.Empty, string.Empty);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("/Login/AccessToken")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> AccessToken()
        {
            var token = await HttpContext.GetTokenAsync("access_token");
            return string.IsNullOrEmpty(token) ? Unauthorized() : Ok(new { token });
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Default", new { area = "" });
        }
    }
}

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
    public class LoginController(AdminApiClient apiClient) : Controller
    {
        [HttpGet("/Login")]
        public IActionResult Index(string? returnUrl)
            => View(new LoginViewModel { ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });

        [HttpPost("/Login")]
        public async Task<IActionResult> Index(LoginViewModel model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var response = await apiClient.PostResultAsync<LoginTokenDto>("Login/login",
                    new { model.Username, model.Password }, cancellationToken);
                if (response.Value is { } token && token.UserId > 0 && !string.IsNullOrEmpty(token.Token)
                    && token.ExpireDate > DateTimeOffset.UtcNow)
                {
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
                    if (token.Role == "Member")
                    {
                        return RedirectToAction("Index", "Default");
                    }
                    if (Url.IsLocalUrl(model.ReturnUrl))
                    {
                        return LocalRedirect(model.ReturnUrl!);
                    }

                    return token.Role switch
                    {
                        "Admin" => RedirectToAction("Index", "Dashboard"),
                        "Agent" => RedirectToAction("Index", "AgentDashboard", new { area = "EstateAgent" }),
                        _ => RedirectToAction("Index", "Default")
                    };
                }

                ModelState.AddModelError(string.Empty, response.StatusCode == HttpStatusCode.Unauthorized
                    ? "Username or password is incorrect."
                    : response.ErrorMessage ?? "Sign in could not be completed. Try again.");
            }

            model.Password = string.Empty;
            ModelState.SetModelValue(nameof(model.Password), string.Empty, string.Empty);
            return View(model);
        }

        [HttpGet("/Register")]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost("/Register")]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
        {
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

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Index));
        }
    }
}

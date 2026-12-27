using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using HomeScope_Dapper_UI.DTOs.AuthDTOs;
using System.Net.Http.Headers;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization(options => options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser().RequireRole("Admin").Build());
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "HomeScope.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/Login";
    options.SlidingExpiration = false;
    options.Events.OnValidatePrincipal = async context =>
    {
        // Validate the saved token with the API so deleted accounts and changed roles cannot keep using a cookie.
        var token = context.Properties.GetTokenValue("access_token");
        var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUserService>();
        var userId = currentUser.GetUserId(context.Principal);
        try
        {
            var client = context.HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("SessionValidation");
            using var request = new HttpRequestMessage(HttpMethod.Get, "Account/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request, context.HttpContext.RequestAborted);
            var profile = response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<AccountProfileDto>(context.HttpContext.RequestAborted)
                : null;
            if (profile is null || profile.UserId != userId
                || profile.Role != context.Principal?.FindFirstValue(ClaimTypes.Role)
                || profile.UserName != context.Principal?.Identity?.Name)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            context.RejectPrincipal();
        }
    };
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<PublicCatalogRequestCache>();
builder.Services.AddTransient<ApiBearerTokenHandler>();
var adminApiBaseUrl = builder.Configuration["AdminApi:BaseUrl"]
    ?? throw new InvalidOperationException("Configure AdminApi:BaseUrl.");
builder.Services.AddHttpClient<AdminApiClient>(client =>
    client.BaseAddress = new Uri(adminApiBaseUrl.TrimEnd('/') + "/", UriKind.Absolute))
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient("SessionValidation", client =>
{
    client.BaseAddress = new Uri(adminApiBaseUrl.TrimEnd('/') + "/", UriKind.Absolute);
    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseStatusCodePagesWithReExecute("/Error/{0}");
app.Use((context, next) =>
{
    var acceptsHtml = context.Request.Headers.Accept
        .Any(h => h?.Contains("text/html", StringComparison.OrdinalIgnoreCase) == true);
    var isAjax = string.Equals(
        context.Request.Headers["X-Requested-With"],
        "XMLHttpRequest",
        StringComparison.OrdinalIgnoreCase);
    var isPartialOrToken =
        context.Request.Path.StartsWithSegments("/Default/Deals", StringComparison.OrdinalIgnoreCase)
        || context.Request.Path.StartsWithSegments("/Property/DetailsContent", StringComparison.OrdinalIgnoreCase)
        || context.Request.Path.StartsWithSegments("/Login/AccessToken", StringComparison.OrdinalIgnoreCase);

    if (!acceptsHtml || isAjax || isPartialOrToken)
    {
        var feature = context.Features.Get<IStatusCodePagesFeature>();
        if (feature is not null)
        {
            feature.Enabled = false;
        }
    }

    return next(context);
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Default}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}");

app.Run();

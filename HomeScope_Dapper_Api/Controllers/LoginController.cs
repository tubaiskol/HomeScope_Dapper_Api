using System.Text;
using HomeScope_Dapper_Api.DTOs.LoginDTOs;
using HomeScope_Dapper_Api.Models;
using HomeScope_Dapper_Api.Repositories.UserRepository;
using HomeScope_Dapper_Api.Tools;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class LoginController(IUserRepository users, IPasswordHasher<AppUser> passwordHasher, IConfiguration configuration) : ControllerBase
    {
        [HttpPost("register")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Register(CreateRegisterDto dto, CancellationToken cancellationToken)
        {
            var user = new AppUser { UserName = dto.Username };
            var hash = passwordHasher.HashPassword(user, dto.Password);
            var userId = await users.CreateAsync(dto, hash, cancellationToken);
            return userId.HasValue
                ? StatusCode(StatusCodes.Status201Created, new { userId = userId.Value })
                : Conflict(new { message = "This username is already taken." });
        }

        [HttpPost("login")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login(CreateLoginDto dto, CancellationToken cancellationToken)
        {
            var user = await users.FindByUsernameAsync(dto.Username, cancellationToken);
            if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return Unauthorized(new { message = "Username or password is incorrect." });
            }

            PasswordVerificationResult verification;
            try
            {
                verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            }
            catch (FormatException)
            {
                verification = PasswordVerificationResult.Failed;
            }

            if (verification == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { message = "Username or password is incorrect." });
            }

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                var updated = await users.UpdatePasswordHashAsync(user.UserID, user.PasswordHash,
                    passwordHasher.HashPassword(user, dto.Password), cancellationToken);
                if (!updated)
                {
                    return Unauthorized(new { message = "Username or password is incorrect." });
                }
            }

            var signingKey = configuration["Jwt:SigningKey"];
            if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
            {
                return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Configure Jwt:SigningKey with at least 32 UTF-8 bytes.");
            }

            var model = new GetCheckAppUserViewModel
            {
                Id = user.UserID, UserName = user.UserName, Role = user.Role, IsExist = true
            };
            return Ok(JwtTokenGenerator.GenerateToken(model, signingKey));
        }
    }
}

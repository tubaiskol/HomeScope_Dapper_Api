using HomeScope_Dapper_Api.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using HomeScope_Dapper_Api.Services;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class TokenCreateController(IConfiguration configuration, ICurrentUserService currentUser) : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateToken(GetCheckAppUserViewModel model)
        {
            if (currentUser.UserId is not { } userId)
                return Unauthorized();

            // This legacy endpoint must never mint another user's identity or role.
            if (model.Id != userId
                || model.Role != User.FindFirstValue(ClaimTypes.Role)
                || model.UserName != User.Identity?.Name)
            {
                return Forbid();
            }

            var signingKey = configuration["Jwt:SigningKey"];
            if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
            {
                return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Configure Jwt:SigningKey with at least 32 UTF-8 bytes.");
            }

            return Ok(JwtTokenGenerator.GenerateToken(model, signingKey));
        }
    }
}

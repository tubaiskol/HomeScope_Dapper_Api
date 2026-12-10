using HomeScope_Dapper_Api.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class TokenCreateController(IConfiguration configuration) : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateToken(GetCheckAppUserViewModel model)
        {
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

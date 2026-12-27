using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    [AllowAnonymous]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ErrorController : Controller
    {
        [HttpGet("/Error")]
        public IActionResult ServerError()
            => RenderStatus(StatusCodes.Status500InternalServerError);

        [HttpGet("/Error/{statusCode:int}")]
        public IActionResult Status(int statusCode)
            => RenderStatus(statusCode);

        private IActionResult RenderStatus(int statusCode)
        {
            var normalized = statusCode is >= 400 and <= 599
                ? statusCode
                : StatusCodes.Status500InternalServerError;

            Response.StatusCode = normalized;
            return View("Status", normalized);
        }
    }
}

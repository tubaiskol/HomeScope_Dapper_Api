using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Agent")]
    public class AgentProfileController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Profile", new { area = "" });
        }
    }
}

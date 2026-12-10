using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Agent")]
    public class LayoutEstateAgentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    public class AgentDashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}

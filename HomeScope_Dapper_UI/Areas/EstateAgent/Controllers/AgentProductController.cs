using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Agent")]
    public class AgentProductController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Inactive()
        {
            return View();
        }
    }
}

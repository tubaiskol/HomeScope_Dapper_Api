using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction(nameof(DashboardController.Index), "Dashboard");
        }
    }
}

using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            if (User.IsInRole("Member"))
            {
                return RedirectToAction("Index", "Default");
            }
            return View();
        }
    }
}

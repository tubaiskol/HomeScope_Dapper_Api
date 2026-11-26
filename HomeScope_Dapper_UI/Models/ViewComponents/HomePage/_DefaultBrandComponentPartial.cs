using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.HomePage
{
    public class _DefaultBrandComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

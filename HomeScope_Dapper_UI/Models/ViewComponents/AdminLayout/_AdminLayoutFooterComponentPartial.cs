using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Models.ViewComponents.AdminLayout
{
    public class _AdminLayoutFooterComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

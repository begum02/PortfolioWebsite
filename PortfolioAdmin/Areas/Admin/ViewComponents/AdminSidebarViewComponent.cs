using Microsoft.AspNetCore.Mvc;

namespace PortfolioAdmin.Areas.Admin.ViewComponents
{
    public class AdminSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

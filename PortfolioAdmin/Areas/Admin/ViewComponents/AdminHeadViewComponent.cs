using Microsoft.AspNetCore.Mvc;

namespace PortfolioAdmin.Areas.Admin.ViewComponents;

public class AdminHeadViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Data;


namespace PortfolioWeb.Controllers
{

    public class ServiceController : Controller
    {
        private readonly PortfolyodbContext _context;

        public ServiceController(PortfolyodbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var services = _context
                .Set<ServicesTable>()   // ✅ DbSet property yok
                .OrderBy(x => x.CreatedAt) // varsa, yoksa kaldır
                .ToList();

            return View(services);      // ❗ PartialView değil
        }
    }
}

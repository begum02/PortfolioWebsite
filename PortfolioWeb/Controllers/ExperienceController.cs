using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Data;


namespace PortfolioWeb.Controllers
{
    

    public class ExperienceController : Controller
    {
        private readonly PortfolyodbContext _context;

        public ExperienceController(PortfolyodbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var experiences = _context
                .Set<ExperiencesTable>()   // ✅ DbSet property olmadan
                .OrderByDescending(x => x.StartDate)
                .ToList();

            return View(experiences);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Data;

namespace PortfolioWeb.Controllers
{
  
    public class ProjectController : Controller
    {
        private readonly PortfolyodbContext _context;

        public ProjectController(PortfolyodbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var projects = _context
                .Set<ProjectsTable>()   // ✅ DbSet yok
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return View(projects);     // ❗ PartialView DEĞİL
        }
    }
}

using Microsoft.AspNetCore.Mvc;

using PortfolioAdmin.Data;


namespace PortfolioWeb.Controllers
{

    public class SkillController : Controller
    {
        private readonly PortfolyodbContext _context;

        public SkillController(PortfolyodbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var skills = _context
                .Set<SkillsTable>()          // ✅ DbSet property yok
         
                .OrderByDescending(x => x.ProficiencyLevel) // varsa, yoksa Id ile sırala
                .ToList();

            return View(skills);             // ❗ PartialView değil
        }
    }
}

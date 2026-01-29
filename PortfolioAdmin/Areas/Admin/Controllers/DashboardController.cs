using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Areas.Admin.Models.ViewModels;
using PortfolioAdmin.Data;


namespace PortfolioAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class DashboardController : Controller
    {
        private readonly PortfolyodbContext _context;

        public DashboardController(PortfolyodbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                // 🔹 SUMMARY CARDS
                TotalProjects = _context.Projects.Count(),
                TotalSkills = _context.Skills.Count(),
                TotalExperiences = _context.Experiences.Count(),
                UnreadMessages = _context.Messages.Count(x => !x.IsRead),

                // 🔹 TOP SKILLS
                TopSkills = _context.Skills
               .OrderByDescending(s => s.ProficiencyPercent)
               .Take(4)
               .Select(s => new TopSkillVm
               {
                   SkillName = s.Name,
                   ProficiencyPercent = s.ProficiencyPercent
               })
               .ToList(),

                // 🔹 RECENT ACTIVITY
                RecentActivities = GetRecentActivities(),
            };

            return View(model);
        }

        private List<ActivityVm> GetRecentActivities()
        {
           var activities = new List<ActivityVm>();
            // Recent Projects
            var recentProjects = _context.Projects
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .Select(p => new ActivityVm
                {
                    Title = p.ProjectName,
                    Type = "Project",
                    Status = "Completed",
                    CreatedAt = p.CreatedAt
                }).ToList();
            activities.AddRange(recentProjects);
            
            // Recent Messages
            var recentMessages = _context.Messages
                .OrderByDescending(m => m.CreatedAt) // ✅ Burayı düzelttim - IsRead yerine CreatedAt
                .Take(5)
                .Select(m => new ActivityVm
                {
                    Title = m.Subject,
                    Type = "Message",
                    Status = m.IsRead ? "Read" : "Unread",
                    CreatedAt = m.CreatedAt
                }).ToList();
            activities.AddRange(recentMessages);
            
            return activities
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToList();
        }
    }
}

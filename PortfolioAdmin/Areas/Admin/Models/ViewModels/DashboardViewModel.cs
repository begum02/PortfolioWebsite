// PortfolioAdmin\Models\ViewModels\DashboardViewModel.cs
using PortfolioAdmin.Data;
using System.Collections.Generic;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }
        public int TotalSkills { get; set; }
        
        public int TotalExperiences { get; set; }
        public int UnreadMessages { get; set; }

        // 🔹 TOP SKILLS
        public List<TopSkillVm> TopSkills { get; set; } = new();

        // 🔹 RECENT ACTIVITY
        public List<ActivityVm> RecentActivities { get; set; } = new();

        // ✅ Yeni: controller'ın atadığı RecentProjects burada olmalı
        public List<ProjectsTable> RecentProjects { get; set; } = new();
    }
}

using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Experiences
{
    public class ExperienceIndexVM
    {
        public List<ExperiencesTable> Experiences { get; set; } = new();

        public int TotalMonths { get; set; }
        public int CompanyCount { get; set; }

        public string CurrentRoleTitle { get; set; } = "-";
        public string CurrentCompanyName { get; set; } = "-";
    }

}

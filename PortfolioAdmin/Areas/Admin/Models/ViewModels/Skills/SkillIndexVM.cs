using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Skills
{
    public class SkillIndexVM
    {
        public List<SkillsTable> Skills { get; set; } = new();

        public int TotalSkills { get; set; }

        public string TopCategoryName { get; set; } = "-";
        public int TopCategoryCount { get; set; }

        public int AverageProficiencyPercent { get; set; } // 0-100
    }
}

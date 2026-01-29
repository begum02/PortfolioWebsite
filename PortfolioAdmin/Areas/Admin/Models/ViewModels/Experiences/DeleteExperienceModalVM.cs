namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Experiences
{
    public class DeleteExperienceModalVM
    {
        public int ExperienceId { get; set; }
        public string ExperienceTitle { get; set; } = ""; // ekranda göstermek için (örn: "Senior Dev @ Google")
    }
}

using System.ComponentModel.DataAnnotations;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Skills
{
    public class SkillFormModalVM
    {
        // Edit için dolu, Add için 0
        public int SkillId { get; set; }

        [Required(ErrorMessage = "Yetenek adı zorunludur")]
        public string SkillName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori zorunludur")]
        public int CategoryId { get; set; }   // ✅ string değil

        [Required(ErrorMessage = "Yetkinlik yüzdesi zorunludur")]
        [Range(0, 100, ErrorMessage = "Yetkinlik 0 ile 100 arasında olmalıdır")]
        public int ProficiencyPercent { get; set; } = 50;
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Experiences
{
    public class ExperienceFormVM
    {
        // Edit için dolu, Add için 0
        public int ExperienceId { get; set; }

        [Required(ErrorMessage = "Pozisyon zorunludur")]
        public string RoleTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Firma adı zorunludur")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Çalışma türü zorunludur")]
        public string EmploymentType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Durum zorunludur")]
        public string Status { get; set; } = string.Empty;

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsCurrent { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur")]
        public string Description { get; set; } = string.Empty;
    }
}

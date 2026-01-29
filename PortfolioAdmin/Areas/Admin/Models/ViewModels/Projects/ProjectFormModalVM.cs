using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Projects
{
    public class ProjectFormModalVM
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Proje adı zorunludur")]
        public string ProjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Proje durumu zorunludur")]
        public string ProjectStatus { get; set; } = string.Empty;

        public string? ProjectDescription { get; set; }

        // Category
        public int? CategoryId { get; set; }
        public List<ProjectCategoriesTable> AllCategories { get; set; } = new();

        // Tech Stack
        public List<TechStackTable> AllTechStacks { get; set; } = new();   // ✅ EKLENDİ
        public List<int> SelectedTechStackIds { get; set; } = new();
        public List<string> NewTechStackNames { get; set; } = new();
    }
}

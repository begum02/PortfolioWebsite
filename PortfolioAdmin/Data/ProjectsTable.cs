using PortfolioAdmin.Data;
namespace PortfolioAdmin.Data
{
    public class ProjectsTable
    {
        public int Id { get; set; }

        public required string ProjectName { get; set; }

        public string? ProjectDescription { get; set; }

        // Sistem tarafından default atanır
        public string ProjectIcon { get; set; } = "grid_view";

        // Published | In Progress | Archived
        public string ProjectStatus { get; set; } = "Published";

        // Category
        public int? CategoryId { get; set; }
        public ProjectCategoriesTable? Category { get; set; }

        // MANY-TO-MANY
        public ICollection<TechStackTable> TechStacks { get; set; }
            = new List<TechStackTable>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
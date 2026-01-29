using System.Collections.Generic;

namespace PortfolioAdmin.Data
{
    public class ProjectCategoriesTable
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<ProjectsTable> Projects { get; set; }
            = new List<ProjectsTable>();
    }
}

using System.Collections.Generic;

namespace PortfolioAdmin.Data
{
    public class SkillCategoriesTable
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<SkillsTable> Skills { get; set; }
            = new List<SkillsTable>();
    }
}

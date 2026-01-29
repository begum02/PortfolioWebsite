namespace PortfolioAdmin.Data
{
    public class TechStackTable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<ProjectsTable> Projects { get; set; } = new List<ProjectsTable>();
    }
}
namespace PortfolioAdmin.Data
{
    public class ServicesTable
    {
        public int Id { get; set; }

        public required string Name { get; set; }          // Web Development
        public required string Description { get; set; }   // Service description

        // Sadece Material Icon adı
        public string Icon { get; set; } = "build";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

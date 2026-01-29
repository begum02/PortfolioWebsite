namespace PortfolioAdmin.Data
{
    public class ExperiencesTable
    {
        public int Id { get; set; }

        public required string RoleTitle { get; set; }     // Senior Frontend Engineer
        public required string CompanyName { get; set; }   // Google
        public required string EmploymentType { get; set; } // Full-time, Part-time...

        public required string Status { get; set; }         // Active, Inactive...

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }              // Current ise null

        public bool IsCurrent { get; set; }

        public required string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

namespace PortfolioAdmin.Data
{
    public class MessagesTable
    {
        public int Id { get; set; }

        public required string FullName { get; set; }
        public required string Email { get; set; }

        public string? Subject { get; set; }   // Opsiyonel

        public required string Content { get; set; }

        public bool IsRead { get; set; } = false;
        public bool IsArchived { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels
{
    public class ActivityVm
    {
        public string Title { get; set; } = "";
        public string Type { get; set; } = "";     // Project, Message, Blog
        public string Status { get; set; } = "";   // Completed, Unread, Updated
        public DateTime CreatedAt { get; set; }
    }
}

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Messages
{
    public class MessageDeleteVM
    {
        public int Id { get; set; }

        // Mesajı tanımlamak için (Subject yerine)
        public string Name { get; set; } = "";
    }
}

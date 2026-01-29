using System.ComponentModel.DataAnnotations;

namespace PortfolioAdmin.Areas.Admin.Models.ViewModels.Services
{
    public class ServiceFormModalVM
    {
        // Edit için dolu, Add için 0
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur")]
        public string ServiceName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hizmet açıklaması zorunludur")]
        public string ServiceDescription { get; set; } = string.Empty;



        // Toggle
        public bool IsActive { get; set; } = true;
    }
}

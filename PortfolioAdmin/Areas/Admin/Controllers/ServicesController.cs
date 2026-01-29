using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Areas.Admin.Models.ViewModels.Services;
using PortfolioAdmin.Data;
using PortfolioAdmin.Migrations;

namespace PortfolioAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ServicesController : Controller
    {
        private readonly PortfolyodbContext _context;

        public ServicesController(PortfolyodbContext context)
        {
            _context = context;
        }

        // ===============================
        // INDEX
        // ===============================
        [HttpGet]
        public IActionResult Index()
        {
            var services = _context.Services.ToList();
            return View("~/Areas/Admin/Views/Services/Index.cshtml", services);
        }

        // ===============================
        // ADD MODAL (GET)
        // ===============================
        [HttpGet]
        public IActionResult AddModal()
        {
            var vm = new ServiceFormModalVM
            {
                ServiceId = 0,
                ServiceName = "",
                ServiceDescription = "",
                IsActive = true
            };

            return PartialView(
                "~/Areas/Admin/Views/Shared/Partials/Services/_ServiceFormModal.cshtml",
                vm
            );
        }

        // ===============================
        // EDIT MODAL (GET)
        // ===============================
        [HttpGet]
        public IActionResult EditModal(int id)
        {
            var service = _context.Services.Find(id);
            if (service == null) return NotFound();

            var vm = new ServiceFormModalVM
            {
                ServiceId = service.Id,
                ServiceName = service.Name,
                ServiceDescription = service.Description,
                IsActive = service.IsActive
            };

            return PartialView(
                "~/Areas/Admin/Views/Shared/Partials/Services/_ServiceFormModal.cshtml",
                vm
            );
        }

        // ===============================
        // SAVE (POST – AJAX)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Save(ServiceFormModalVM vm)
        {
            if (!ModelState.IsValid)
                return PartialView("~/Areas/Admin/Views/Shared/Partials/Services/_ServiceFormModal.cshtml", vm);

            var name = NormalizeName(vm.ServiceName);

            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError(nameof(vm.ServiceName), "Hizmet adı zorunludur.");
                return PartialView("~/Areas/Admin/Views/Shared/Partials/Services/_ServiceFormModal.cshtml", vm);
            }

            if (vm.ServiceId == 0)
            {
                // UI için erken kontrol (kullanıcıya hızlı mesaj)
                var exists = _context.Services.Any(s => s.Name.ToLower() == name.ToLower());
                if (exists)
                    return Json(new { success = false, message = "Bu hizmet zaten kayıtlı." });

                _context.Services.Add(new ServicesTable
                {
                    Name = name,
                    Description = vm.ServiceDescription,
                    IsActive = vm.IsActive,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                var entity = _context.Services.Find(vm.ServiceId);
                if (entity == null) return NotFound();

                var exists = _context.Services.Any(s => s.Id != vm.ServiceId && s.Name.ToLower() == name.ToLower());
                if (exists)
                    return Json(new { success = false, message = "Bu isimde başka bir hizmet zaten var." });

                entity.Name = name;
                entity.Description = vm.ServiceDescription;
                entity.IsActive = vm.IsActive;
                entity.UpdatedAt = DateTime.UtcNow;
            }

            try
            {
                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (DbUpdateException)
            {
                // ✅ DB Unique Index yakalarsa buraya düşer
                return Json(new { success = false, message = "Bu hizmet zaten kayıtlı." });
            }
        }

        private string? NormalizeName(string input)
        {
            var s = (input ?? "").Trim();
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            return s;
        }


        // ===============================
        // DELETE MODAL (GET)
        // ===============================
        [HttpGet]
        public IActionResult DeleteModal(int id)
        {
            var service = _context.Services.Find(id);
            if (service == null) return NotFound();

            var vm = new DeleteServiceModalVM
            {
                ServiceId = service.Id,
                ServiceName = service.Name
            };

            return PartialView(
                "~/Areas/Admin/Views/Shared/Partials/Services/_DeleteServiceModal.cshtml",
                vm
            );
        }

        // ===============================
        // DELETE (POST – AJAX)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
 
        public IActionResult Delete(int id)
        {
            try
            {
                var service = _context.Services.Find(id);

                // zaten silinmişse: başarı gibi davran
                if (service == null)
                    return Json(new { success = true });

                _context.Services.Remove(service);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (DbUpdateConcurrencyException)
            {
                // aynı kayıt zaten silindiyse/0 row döndüyse: başarı gibi davran
                return Json(new { success = true });
            }
        }

    }
}

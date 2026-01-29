using Microsoft.AspNetCore.Mvc;
using PortfolioAdmin.Areas.Admin.Models.ViewModels.Experiences;
using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExperiencesController : Controller
    {
        private readonly PortfolyodbContext _context;

        public ExperiencesController(PortfolyodbContext context)
        {
            _context = context;
        }

        // LIST (✅ Yeni VM ile)
        public IActionResult Index()
        {
            var experiences = _context.Experiences
                .OrderByDescending(x => x.IsCurrent)
                .ThenByDescending(x => x.StartDate)
                .ToList();

            // ✅ Şirket sayısı (benzersiz)
            var companyCount = experiences
                .Where(x => !string.IsNullOrWhiteSpace(x.CompanyName))
                .Select(x => x.CompanyName!.Trim().ToLowerInvariant())
                .Distinct()
                .Count();

            // ✅ Mevcut pozisyon (IsCurrent=true varsa)
            var current = experiences.FirstOrDefault(x => x.IsCurrent);

            var currentRoleTitle = current != null && !string.IsNullOrWhiteSpace(current.RoleTitle)
                ? current.RoleTitle
                : "-";

            var currentCompanyName = current != null && !string.IsNullOrWhiteSpace(current.CompanyName)
                ? current.CompanyName
                : "-";

            // ✅ Toplam süre (AY üzerinden) -> TotalMonths
            int totalMonths = 0;

            foreach (var e in experiences)
            {
                var start = e.StartDate.Date;

                // current ise bugün, değilse EndDate varsa onu kullan; yoksa start
                var end = e.IsCurrent
                    ? DateTime.Today
                    : (e.EndDate?.Date ?? e.StartDate.Date);

                if (end < start) continue;

                var months =
                    (end.Year - start.Year) * 12 +
                    end.Month - start.Month;

                // aynı ay ise en az 1 ay say (istersen kaldırabilirsin)
                if (months == 0)
                    months = 1;

                totalMonths += months;
            }

            var vm = new ExperienceIndexVM
            {
                Experiences = experiences,
                TotalMonths = totalMonths,
                CompanyCount = companyCount,
                CurrentRoleTitle = currentRoleTitle,
                CurrentCompanyName = currentCompanyName
            };

            return View(vm);
        }

        // ADD MODAL (GET)
        public IActionResult AddModal()
        {
            var vm = new ExperienceFormVM
            {
                ExperienceId = 0,
                StartDate = DateTime.Today,
                IsCurrent = false
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Experiences/_ExperienceFormModal.cshtml", vm);
        }

        // EDIT MODAL (GET)
        public IActionResult EditModal(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null) return NotFound();

            var vm = new ExperienceFormVM
            {
                ExperienceId = experience.Id,
                RoleTitle = experience.RoleTitle,
                CompanyName = experience.CompanyName,
                EmploymentType = experience.EmploymentType,
                Status = experience.Status,
                StartDate = experience.StartDate,
                EndDate = experience.EndDate,
                IsCurrent = experience.IsCurrent,
                Description = experience.Description
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Experiences/_ExperienceFormModal.cshtml", vm);
        }

        // DELETE MODAL (GET)
        public IActionResult DeleteModal(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null) return NotFound();

            var vm = new DeleteExperienceModalVM
            {
                ExperienceId = experience.Id,
                ExperienceTitle = $"{experience.RoleTitle} @ {experience.CompanyName}"
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Experiences/_DeleteExperienceModal.cshtml", vm);
        }

        // SAVE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
    
        public IActionResult Save(ExperienceFormVM model)
        {
            // ✅ DB constraint ile uyumlu hale getir (normalize + validasyon)

            // 1) IsCurrent seçildiyse EndDate mutlaka NULL olmalı
            if (model.IsCurrent)
            {
                model.EndDate = null;
            }
            else
            {
                // 2) Current değilse EndDate zorunlu (constraint bunu istiyor olabilir)
                if (!model.EndDate.HasValue)
                {
                    ModelState.AddModelError(nameof(model.EndDate), "Bitiş tarihi zorunludur (Mevcut değilse).");
                }
            }

            // 3) Tarih mantığı kontrolü (EndDate varsa StartDate'den küçük olamaz)
            if (model.EndDate.HasValue && model.EndDate.Value.Date < model.StartDate.Date)
            {
                ModelState.AddModelError(nameof(model.EndDate), "Bitiş tarihi başlangıç tarihinden önce olamaz.");
            }

            if (!ModelState.IsValid)
            {
                return PartialView("~/Areas/Admin/Views/Shared/Partials/Experiences/_ExperienceFormModal.cshtml", model);
            }

            if (model.ExperienceId == 0)
            {
                var entity = new ExperiencesTable
                {
                    RoleTitle = model.RoleTitle,
                    CompanyName = model.CompanyName,
                    EmploymentType = model.EmploymentType,
                    Status = model.Status,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,     // ✅ normalize edilmiş hali
                    IsCurrent = model.IsCurrent,
                    Description = model.Description,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Experiences.Add(entity);
            }
            else
            {
                var entity = _context.Experiences.Find(model.ExperienceId);
                if (entity == null) return NotFound();

                entity.RoleTitle = model.RoleTitle;
                entity.CompanyName = model.CompanyName;
                entity.EmploymentType = model.EmploymentType;
                entity.Status = model.Status;
                entity.StartDate = model.StartDate;
                entity.EndDate = model.EndDate;   // ✅ normalize edilmiş hali
                entity.IsCurrent = model.IsCurrent;
                entity.Description = model.Description;
                entity.UpdatedAt = DateTime.UtcNow;
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


        // DELETE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null) return NotFound();

            _context.Experiences.Remove(experience);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}

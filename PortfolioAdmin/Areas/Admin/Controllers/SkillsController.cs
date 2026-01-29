using Microsoft.AspNetCore.Mvc;
using PortfolioAdmin.Data;
using System;
using System.Linq;
using PortfolioAdmin.Areas.Admin.Models.ViewModels.Skills;
using Microsoft.EntityFrameworkCore;

namespace PortfolioAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillsController : Controller
    {
        private readonly PortfolyodbContext _portfolyodbContext;
          
        public SkillsController(PortfolyodbContext portfolyodbContext)
        {
            _portfolyodbContext = portfolyodbContext;
        }

        public IActionResult Index()
        {
            var skills = _portfolyodbContext.Skills
                .Include(s => s.Category)
                .AsNoTracking()
                .ToList();

            // En popüler kategori
            var topCategory = skills
                .Where(s => s.Category != null)
                .GroupBy(s => s.Category!.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefault();

            // Ortalama yetkinlik
            var avg = skills.Count > 0
                ? (int)Math.Round(skills.Average(s => s.ProficiencyPercent))
                : 0;

            avg = Math.Clamp(avg, 0, 100);

            var vm = new SkillIndexVM
            {
                Skills = skills,
                TotalSkills = skills.Count,
                TopCategoryName = topCategory?.Name ?? "-",
                TopCategoryCount = topCategory?.Count ?? 0,
                AverageProficiencyPercent = avg
            };

            return View(vm);
        }

        // GET: /Skills/EditModal?id=5
        public IActionResult EditModal(int id)
        {
            var skill = _portfolyodbContext.Skills.Find(id);
            if (skill == null) return NotFound();

            ViewBag.SkillCategories = _portfolyodbContext.SkillCategories.ToList();

            var vm = new SkillFormModalVM
            {
                SkillId = skill.Id,
                SkillName = skill.Name,
                CategoryId = skill.CategoryId,
                ProficiencyPercent = skill.ProficiencyPercent
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Skills/_SkillFormModal.cshtml", vm);
        }

        // GET: /Skills/DeleteModal?id=5
        public IActionResult DeleteModal(int id)
        {
            var skill = _portfolyodbContext.Skills.Find(id);
            if (skill == null) return NotFound();

            var vm = new DeleteSkillModalVM
            {
                SkillId = skill.Id,
                SkillName = skill.Name
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Skills/_DeleteSkillModal.cshtml", vm);
        }

        // POST: Save (Create or Update from modal)
        [HttpPost]
        [ValidateAntiForgeryToken]
    
        public IActionResult Save(SkillFormModalVM model)
        {
            ViewBag.SkillCategories = _portfolyodbContext.SkillCategories.ToList();

            if (!ModelState.IsValid)
                return PartialView("~/Areas/Admin/Views/Shared/Partials/Skills/_SkillFormModal.cshtml", model);

            if (model.SkillId == 0)
            {
                _portfolyodbContext.Skills.Add(new SkillsTable
                {
                    Name = model.SkillName,
                    CategoryId = model.CategoryId,
                    ProficiencyPercent = model.ProficiencyPercent,
                    Icon = "",
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                var existing = _portfolyodbContext.Skills.Find(model.SkillId);
                if (existing == null) return NotFound();

                existing.Name = model.SkillName;
                existing.CategoryId = model.CategoryId;
                existing.ProficiencyPercent = model.ProficiencyPercent;
                existing.CreatedAt= DateTime.UtcNow;
            }

            _portfolyodbContext.SaveChanges();
            return Json(new { success = true });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var skill = _portfolyodbContext.Skills.Find(id);

            if (skill == null)
                return NotFound();

            _portfolyodbContext.Skills.Remove(skill);
            _portfolyodbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        // kept original Create/Edit methods for compatibility (optional)
        [HttpPost]
        public IActionResult Create(SkillsTable skill)
        {
            if (ModelState.IsValid)
            {
                _portfolyodbContext.Skills.Add(skill);
                _portfolyodbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(skill);
        }

        // GET: /Admin/Skills/AddModal
        [HttpGet]
        public IActionResult AddModal()
        {
            ViewBag.SkillCategories = _portfolyodbContext.SkillCategories.ToList();

            var vm = new SkillFormModalVM
            {
                SkillId = 0,
                SkillName = "",
                CategoryId = _portfolyodbContext.SkillCategories.Select(c => (int?)c.Id).FirstOrDefault() ?? 0,
                ProficiencyPercent = 50
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Skills/_SkillFormModal.cshtml", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SkillsTable skill)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var skilledit = _portfolyodbContext.Skills.Find(skill.Id);
            if (skill == null)
                return NotFound();

            skilledit.Name = skill.Name;
            skilledit.Icon = skill.Icon;
            skilledit.CategoryId = skill.CategoryId;
            skilledit.ProficiencyPercent = skill.ProficiencyPercent;

            _portfolyodbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Areas.Admin.Models.ViewModels.Projects;
using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectsController : Controller
    {
        private readonly PortfolyodbContext _portfolyodbContext;

        public ProjectsController(PortfolyodbContext portfolyodbContext)
        {
            _portfolyodbContext = portfolyodbContext;
        }

        public IActionResult Index()
        {
            var projects = _portfolyodbContext.Projects          // veya _context.Set<ProjectsTable>()
                .Include(p => p.Category)            // kategoriyi yükle
                .Include(p => p.TechStacks)          // varsa teknoloji ilişkisini de yükle
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(projects);
        }

        // Add Modal (GET)
        public IActionResult AddModal()
        {
            var vm = new ProjectFormModalVM
            {
                ProjectId = 0,
                AllTechStacks = _portfolyodbContext.TechStacks.ToList(),
                AllCategories = _portfolyodbContext.ProjectCategories.ToList()
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Projects/_ProjectFormModal.cshtml", vm);
        }

        // Edit Modal (GET)
        public IActionResult EditModal(int id)
        {
            var project = _portfolyodbContext.Projects
                .Include(p => p.TechStacks)
                .FirstOrDefault(p => p.Id == id);

            if (project == null) return NotFound();

            var vm = new ProjectFormModalVM
            {
                ProjectId = project.Id,
                ProjectName = project.ProjectName,
                ProjectDescription = project.ProjectDescription,
                ProjectStatus = project.ProjectStatus,
                CategoryId = project.CategoryId,
                SelectedTechStackIds = project.TechStacks.Select(t => t.Id).ToList(),
                AllTechStacks = _portfolyodbContext.TechStacks.ToList(),
                AllCategories = _portfolyodbContext.ProjectCategories.ToList()
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Projects/_ProjectFormModal.cshtml", vm);
        }

        // Save (POST) - ✅ NewTechStackNames parametresi eklendi
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Save(ProjectFormModalVM model, string[] NewTechStackNames)
        //{
        //    // Debug logging
        //    Console.WriteLine($"=== SAVE ACTION ===");
        //    Console.WriteLine($"ProjectId: {model.ProjectId}");
        //    Console.WriteLine($"SelectedTechStackIds: {string.Join(", ", model.SelectedTechStackIds ?? new List<int>())}");
        //    Console.WriteLine($"NewTechStackNames: {string.Join(", ", NewTechStackNames ?? Array.Empty<string>())}");

        //    if (!ModelState.IsValid)
        //    {
        //        model.AllTechStacks = _portfolyodbContext.TechStacks.ToList();
        //        model.AllCategories = _portfolyodbContext.ProjectCategories.ToList();
        //        return PartialView("~/Areas/Admin/Views/Shared/Partials/Projects/_ProjectFormModal.cshtml", model);
        //    }

        //    // ✅ Yeni tech stack'leri veritabanına ekle
        //    var newTechStackIds = new List<int>();
        //    if (NewTechStackNames != null && NewTechStackNames.Length > 0)
        //    {
        //        foreach (var techName in NewTechStackNames.Distinct())
        //        {
        //            if (string.IsNullOrWhiteSpace(techName)) continue;

        //            // Zaten var mı kontrol et (case-insensitive)
        //            var existing = _portfolyodbContext.TechStacks
        //                .FirstOrDefault(t => t.Name.ToLower() == techName.ToLower());

        //            if (existing == null)
        //            {
        //                // Yeni tech stack oluştur
        //                var newTech = new TechStackTable
        //                {
        //                    Name = techName.Trim()
        //                };
        //                _portfolyodbContext.TechStacks.Add(newTech);
        //                _portfolyodbContext.SaveChanges(); // ← ID almak için kaydet

        //                newTechStackIds.Add(newTech.Id);
        //                Console.WriteLine($"New tech stack created: {newTech.Name} (ID: {newTech.Id})");
        //            }
        //            else
        //            {
        //                newTechStackIds.Add(existing.Id);
        //                Console.WriteLine($"Tech stack already exists: {existing.Name} (ID: {existing.Id})");
        //            }
        //        }
        //    }

        //    // ✅ Mevcut ve yeni ID'leri birleştir
        //    var allTechStackIds = (model.SelectedTechStackIds ?? new List<int>())
        //        .Concat(newTechStackIds)
        //        .Distinct()
        //        .ToList();

        //    Console.WriteLine($"All Tech Stack IDs (combined): {string.Join(", ", allTechStackIds)}");

        //    if (model.ProjectId == 0)
        //    {
        //        // YENİ PROJE
        //        var newProject = new ProjectsTable
        //        {
        //            ProjectName = model.ProjectName,
        //            ProjectDescription = model.ProjectDescription,
        //            ProjectStatus = model.ProjectStatus,
        //            CategoryId = model.CategoryId,
        //            CreatedAt = DateTime.UtcNow,
        //            LastUpdated = DateTime.UtcNow
        //        };

        //        // ✅ Tech stack ilişkilerini ekle
        //        if (allTechStackIds.Any())
        //        {
        //            var techStacks = _portfolyodbContext.TechStacks
        //                .Where(t => allTechStackIds.Contains(t.Id))
        //                .ToList();

        //            newProject.TechStacks = techStacks;
        //            Console.WriteLine($"Added {techStacks.Count} tech stacks to new project");
        //        }

        //        _portfolyodbContext.Projects.Add(newProject);
        //    }
        //    else
        //    {
        //        // DÜZENLEME
        //        var existingProject = _portfolyodbContext.Projects
        //            .Include(p => p.TechStacks)
        //            .FirstOrDefault(p => p.Id == model.ProjectId);

        //        if (existingProject == null) return NotFound();

        //        existingProject.ProjectName = model.ProjectName;
        //        existingProject.ProjectDescription = model.ProjectDescription;
        //        existingProject.ProjectStatus = model.ProjectStatus;
        //        existingProject.CategoryId = model.CategoryId;
        //        existingProject.LastUpdated = DateTime.UtcNow;

        //        // ✅ Tech stack güncelleme
        //        Console.WriteLine($"Clearing existing tech stacks (count: {existingProject.TechStacks.Count})");
        //        existingProject.TechStacks.Clear();

        //        if (allTechStackIds.Any())
        //        {
        //            var techStacks = _portfolyodbContext.TechStacks
        //                .Where(t => allTechStackIds.Contains(t.Id))
        //                .ToList();

        //            foreach (var tech in techStacks)
        //            {
        //                existingProject.TechStacks.Add(tech);
        //                Console.WriteLine($"Added tech stack: {tech.Name} (ID: {tech.Id})");
        //            }

        //            Console.WriteLine($"Total tech stacks after update: {existingProject.TechStacks.Count}");
        //        }
        //    }

        //    _portfolyodbContext.SaveChanges();
        //    Console.WriteLine("Changes saved successfully!");

        //    return RedirectToAction("Index");
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(ProjectFormModalVM model, string[] NewTechStackNames)
        {
            Console.WriteLine($"=== SAVE ACTION ===");
            Console.WriteLine($"ProjectId: {model.ProjectId}");

            if (!ModelState.IsValid)
            {
                model.AllTechStacks = _portfolyodbContext.TechStacks.ToList();
                model.AllCategories = _portfolyodbContext.ProjectCategories.ToList();
                return PartialView("~/Areas/Admin/Views/Shared/Partials/Projects/_ProjectFormModal.cshtml", model);
            }

            // ===============================
            // ⭐ ICON: CategoryName → Icon
            // ===============================
            string? categoryName = null;

            if (model.CategoryId.HasValue)
            {
                categoryName = _portfolyodbContext.ProjectCategories
                    .Where(c => c.Id == model.CategoryId.Value)
                    .Select(c => c.Name)
                    .FirstOrDefault();
            }

            string icon = GetDefaultIconByCategory(categoryName); // ⭐ ICON

            // ===============================
            // YENİ TECH STACK EKLEME (AYNI)
            // ===============================
            var newTechStackIds = new List<int>();

            if (NewTechStackNames != null && NewTechStackNames.Length > 0)
            {
                foreach (var techName in NewTechStackNames.Distinct())
                {
                    if (string.IsNullOrWhiteSpace(techName)) continue;

                    var existing = _portfolyodbContext.TechStacks
                        .FirstOrDefault(t => t.Name.ToLower() == techName.ToLower());

                    if (existing == null)
                    {
                        var newTech = new TechStackTable
                        {
                            Name = techName.Trim()
                        };

                        _portfolyodbContext.TechStacks.Add(newTech);
                        _portfolyodbContext.SaveChanges();

                        newTechStackIds.Add(newTech.Id);
                    }
                    else
                    {
                        newTechStackIds.Add(existing.Id);
                    }
                }
            }

            var allTechStackIds = (model.SelectedTechStackIds ?? new List<int>())
                .Concat(newTechStackIds)
                .Distinct()
                .ToList();

            // ===============================
            // CREATE / UPDATE
            // ===============================
            if (model.ProjectId == 0)
            {
                // 🆕 YENİ PROJE
                var newProject = new ProjectsTable
                {
                    ProjectName = model.ProjectName,
                    ProjectDescription = model.ProjectDescription,
                    ProjectStatus = model.ProjectStatus,
                    CategoryId = model.CategoryId,

                    ProjectIcon = icon, // ⭐ ICON DB’YE KAYDEDİLİYOR

                    CreatedAt = DateTime.UtcNow,
                    LastUpdated = DateTime.UtcNow
                };

                if (allTechStackIds.Any())
                {
                    newProject.TechStacks = _portfolyodbContext.TechStacks
                        .Where(t => allTechStackIds.Contains(t.Id))
                        .ToList();
                }

                _portfolyodbContext.Projects.Add(newProject);
            }
            else
            {
                // ✏️ GÜNCELLEME
                var existingProject = _portfolyodbContext.Projects
                    .Include(p => p.TechStacks)
                    .FirstOrDefault(p => p.Id == model.ProjectId);

                if (existingProject == null)
                    return NotFound();

                existingProject.ProjectName = model.ProjectName;
                existingProject.ProjectDescription = model.ProjectDescription;
                existingProject.ProjectStatus = model.ProjectStatus;
                existingProject.CategoryId = model.CategoryId;

                existingProject.ProjectIcon = icon; // ⭐ ICON GÜNCELLENİYOR
                existingProject.LastUpdated = DateTime.UtcNow;

                existingProject.TechStacks.Clear();

                if (allTechStackIds.Any())
                {
                    var techStacks = _portfolyodbContext.TechStacks
                        .Where(t => allTechStackIds.Contains(t.Id))
                        .ToList();

                    foreach (var tech in techStacks)
                    {
                        existingProject.TechStacks.Add(tech);
                    }
                }
            }

            _portfolyodbContext.SaveChanges();
            Console.WriteLine("Changes saved successfully!");

            return RedirectToAction("Index");
        }



        // Delete Modal (GET)
        public IActionResult DeleteModal(int id)
        {
            var project = _portfolyodbContext.Projects.Find(id);
            if (project == null) return NotFound();

            var vm = new DeleteProjectModalVM
            {
                ProjectId = project.Id,
                ProjectName = project.ProjectName
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Projects/_DeleteProjectModal.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var project = _portfolyodbContext.Projects.Find(id);
            if (project == null) return NotFound();

            _portfolyodbContext.Projects.Remove(project);
            _portfolyodbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        private string GetDefaultIconByCategory(string? categoryName)
        {
            return categoryName switch
            {
                "Web Geliştirme" => "public",
                "Frontend" => "web",
                "Backend / API" => "dns",
                "Full Stack" => "layers",
                "Mobil Uygulama" => "smartphone",
                "Masaüstü Uygulama" => "desktop_windows",
                "Veri Tabanı" => "storage",
                "DevOps" => "settings",
                "UI / UX Tasarım" => "brush",
                "E-Ticaret" => "shopping_cart",
                "Yapay Zeka / Veri" => "smart_toy",
                _ => "grid_view"
            };
        }

    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Data;

namespace PortfolioWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortfolyodbContext _context;

        public HomeController(PortfolyodbContext context)
        {
            _context = context;
        }

        // GET
        public IActionResult Index()
        {
            LoadCommonViewData();
            return View();
        }
        // Eðer tarayýcýyla /Messages/Send adresine GET ile eriþilirse kullanýcýyý ana sayfaya yönlendir
        [HttpGet]
        public IActionResult Send()
        {
            return RedirectToAction("Index", "Home");
        }


        // POST — form sayfa yenilenerek gönderilecek, redirect yok, AJAX yok
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(MessageFormModel model)
        {
            LoadCommonViewData(); // sayfa tekrar render edilecekse gereken veriler

            if (!ModelState.IsValid)
            {
                return View();
            }

            var msg = new MessagesTable
            {
                FullName = model.FullName,
                Email = model.Email,
                Subject = model.Subject,
                Content = model.Message,
                IsRead = false,
                IsArchived = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();

            ViewData["MessageSuccess"] = "Mesajýnýz gönderildi. Teþekkürler.";
            return View();
        }

        private void LoadCommonViewData()
        {
            var projects = _context.Projects
                .Include(p => p.TechStacks)
                .Include(p => p.Category)      // ? BUNU EKLE
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToList();

            var experiences = _context.Experiences
                .OrderByDescending(e => e.StartDate)
                .ToList();

            var services = _context.Services
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            var skills = _context.Skills
                .Include(s => s.Category)
                .OrderByDescending(s => s.ProficiencyPercent)
                .ToList();

            ViewData["Projects"] = projects;
            ViewData["Experiences"] = experiences;
            ViewData["Services"] = services;
            ViewData["Skills"] = skills;
        }

        public class MessageFormModel
        {
            [Required] public string FullName { get; set; } = string.Empty;
            [Required, EmailAddress] public string Email { get; set; } = string.Empty;
            public string Subject { get; set; } = string.Empty;
            [Required] public string Message { get; set; } = string.Empty;
        }
    }
}

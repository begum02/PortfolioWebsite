using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAdmin.Areas.Admin.Models.ViewModels.Messages;
using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessagesController : Controller
    {
        private readonly PortfolyodbContext _context;

        public MessagesController(PortfolyodbContext context)
        {
            _context = context;
        }

        // Mesaj Kutusu (Liste)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var messages = await _context.Messages
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(messages);
        }

        // Modal: Mesaj görüntüleme (AJAX YOK) -> burada okundu yapılır
        [HttpGet]
        public async Task<IActionResult> ViewModal(int id)
        {
            var msg = await _context.Messages
                .FirstOrDefaultAsync(x => x.Id == id);

            if (msg == null)
                return NotFound();

            // ✅ Görüntülenince okundu
            if (!msg.IsRead)
            {
                msg.IsRead = true;
                await _context.SaveChangesAsync();
            }

            // ✅ Entity -> VM
            var vm = new MessageDetailVM
            {
                Subject = msg.Subject,
                SenderName = msg.FullName,
                SenderEmail = msg.Email,
                DateReceived = msg.CreatedAt,
                Body = msg.Subject,
                Content=msg.Content
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Messages/_ViewMessageModal.cshtml", vm);
        }

        // Modal: Silme onayı (VM ile)
        [HttpGet]
        public async Task<IActionResult> DeleteModal(int id)
        {
            var msg = await _context.Messages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (msg == null)
                return NotFound();

            // ✅ Entity → VM
            var vm = new MessageDeleteVM
            {
                Id = msg.Id,
                Name = msg.Subject // veya msg.Name her neyse
            };

            return PartialView("~/Areas/Admin/Views/Shared/Partials/Messages/_DeleteMessageModal.cshtml", vm);
        }
        // Silme (AJAX YOK) -> silip Index'e dön
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var msg = await _context.Messages.FirstOrDefaultAsync(x => x.Id == id);
            if (msg == null)
                return NotFound();

            _context.Messages.Remove(msg);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}

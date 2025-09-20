using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySocialApp.Data;
using MySocialApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class FriendController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FriendController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<IActionResult> Requests()
        {
            var userId = _userManager.GetUserId(User);

            var requests = await _context.FriendRequests
                .Include(f => f.Sender)
                .Where(f => f.ReceiverId == userId && !f.IsAccepted)
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Send(string id)
        {
            var senderId = _userManager.GetUserId(User);

            if (!_context.FriendRequests.Any(f =>
                (f.SenderId == senderId && f.ReceiverId == id) ||
                (f.SenderId == id && f.ReceiverId == senderId)))
            {
                var request = new FriendRequest
                {
                    SenderId = senderId,
                    ReceiverId = id
                };
                _context.FriendRequests.Add(request);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Accept(int id)
        {
            var request = await _context.FriendRequests.FindAsync(id);
            if (request != null)
            {
                request.IsAccepted = true;
                _context.FriendRequests.Update(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Requests));
        }
        public async Task<IActionResult> Decline(int id)
        {
            var request = await _context.FriendRequests.FindAsync(id);
            if (request != null)
            {
                _context.FriendRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Requests));
        }
    }
}

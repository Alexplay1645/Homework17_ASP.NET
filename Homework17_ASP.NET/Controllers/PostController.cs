using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySocialApp.Data;
using MySocialApp.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (post.UserId != userId && !User.IsInRole("Moderator") && !User.IsInRole("Admin"))
                return Forbid();

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

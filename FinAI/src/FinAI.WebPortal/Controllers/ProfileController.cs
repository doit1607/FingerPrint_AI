using FinAI.Infrastructure.Data;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class ProfileController : Controller
    {
        private readonly FinAIDbContext _context;
        public ProfileController(FinAIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int userId = 1;
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                return NotFound();
            }
            var model = new ProfileViewModel
            {
                UserId = user.UserId,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = _context.Users.FirstOrDefault(u => u.UserId == model.UserId);
            if (user == null) return NotFound();

            var names = model.FullName.Split(' ');
            user.FirstName = names.First();
            user.LastName = string.Join(" ", names.Skip(1));

            user.PhoneNumber = model.PhoneNumber;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thông tin thành công";
            return RedirectToAction("Index");
        }
    }
}

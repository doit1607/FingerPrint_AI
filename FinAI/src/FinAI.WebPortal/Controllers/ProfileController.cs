using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

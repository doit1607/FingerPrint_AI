using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

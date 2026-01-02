using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

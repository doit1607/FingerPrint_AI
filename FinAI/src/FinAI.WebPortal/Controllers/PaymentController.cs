using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

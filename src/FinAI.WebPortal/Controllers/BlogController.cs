using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail(int id)
        {
            ViewBag.ArticleId = id;
            return View();
        }
    }
}

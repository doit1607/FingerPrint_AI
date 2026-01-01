using Microsoft.AspNetCore.Mvc;
using Services;
using FinAI.ViewModels;

namespace FinAI.WebPortal.Controllers
{
    public class MBTITestController : Controller
    {
        private readonly IMBTITestService _mbtiTestService;

        public MBTITestController(IMBTITestService mbtiTestService)
        {
            _mbtiTestService = mbtiTestService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetQuestions()
        {
            try
            {
                var questions = await _mbtiTestService.GetAllTestQuestionsAsync();
                return Json(new { success = true, data = questions });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API: Lấy tất cả loại tính cách (cho fallback nếu cần)
        [HttpGet]
        public async Task<IActionResult> GetPersonalityTypes()
        {
            try
            {
                var types = await _mbtiTestService.GetAllPersonalityTypesAsync();
                return Json(new { success = true, data = types });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitTest([FromBody] SubmitMBTITestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
                }

                var result = await _mbtiTestService.SubmitTestAsync(model);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Có lỗi xảy ra: {ex.Message}"
                });
            }
        }

        // API: Lấy kết quả theo type code
        [HttpGet]
        public async Task<IActionResult> GetPersonalityType(string typeCode)
        {
            try
            {
                var result = await _mbtiTestService.GetPersonalityTypeByCodeAsync(typeCode);
                if (result == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy loại tính cách" });
                }
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}

using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("Admin")]
    public class PersonalityTypeManagementController : Controller
    {
        private readonly IPersonalityTypeService _personalityTypeService;
        private readonly ITestManagementService _testManagementService;
        public PersonalityTypeManagementController(IPersonalityTypeService personalityTypeService, ITestManagementService testManagementService)
        {
            _personalityTypeService = personalityTypeService;
            _testManagementService = testManagementService;
        }

        [Route("PersonalityTypes")]
        public async Task<IActionResult> PersonalityTypes(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            Guid? categoryFilter = null)
        {
            try
            {
                var viewModel = await _personalityTypeService.GetPersonalityTypesAsync(
                    page,
                    pageSize,
                    searchTerm,
                    categoryFilter);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi tải danh sách loại tính cách";
                return RedirectToAction("Dashboard");
            }
        }


        [HttpGet]
        [Route("CreatePersonalityType")]
        public async Task<IActionResult> CreatePersonalityType()
        {
            try
            {
                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;
                return View(new CreatePersonalityTypeViewModel());
            }
            catch (Exception)
            {
                TempData["Error"] = "Có lỗi xảy ra";
                return RedirectToAction("PersonalityTypes");
            }
        }

        [HttpPost]
        [Route("CreatePersonalityType")]
        public async Task<IActionResult> CreatePersonalityType([FromBody] CreatePersonalityTypeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                var success = await _personalityTypeService.CreatePersonalityTypeAsync(model);

                if (success)
                {
                    return Json(new { success = true, message = $"Đã tạo loại tính cách {model.TypeCode} thành công!" });
                }
                else
                {
                    return Json(new { success = false, message = "Mã loại tính cách đã tồn tại hoặc có lỗi xảy ra" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi tạo loại tính cách", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetPersonalityType/{id}")]
        public async Task<IActionResult> GetPersonalityType(Guid id)
        {
            try
            {
                var personalityType = await _personalityTypeService.GetPersonalityTypeByIdAsync(id);

                if (personalityType == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy loại tính cách" });
                }

                return Json(new { success = true, data = personalityType });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi tải dữ liệu",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpGet]
        [Route("EditPersonalityType/{id}")]
        public async Task<IActionResult> EditPersonalityType(Guid id)
        {
            try
            {
                var personalityType = await _personalityTypeService.GetPersonalityTypeByIdAsync(id);

                if (personalityType == null)
                {
                    TempData["Error"] = "Không tìm thấy loại tính cách";
                    return RedirectToAction("PersonalityTypes");
                }

                var model = new UpdatePersonalityTypeViewModel
                {
                    TypeId = personalityType.TypeId,
                    CategoryId = personalityType.CategoryId,
                    TypeCode = personalityType.TypeCode,
                    TypeName = personalityType.TypeName,
                    TypeNickname = personalityType.TypeNickname,
                    Description = personalityType.Description,
                    StrengthsText = Helper.ConvertJsonArrayToText(personalityType.Strengths),
                    WeaknessesText = Helper.ConvertJsonArrayToText(personalityType.Weaknesses),
                    CareerPathsText = Helper.ConvertJsonArrayToText(personalityType.CareerPaths),
                    FamousPersonsText = Helper.ConvertJsonArrayToText(personalityType.FamousPersons),
                    DevelopmentAdvice = Helper.ConvertJsonArrayToText(personalityType.DevelopmentAdvice)
                };

                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra";
                return RedirectToAction("PersonalityTypes");
            }
        }

        [HttpPost]
        [Route("EditPersonalityType/{id}")]
        public async Task<IActionResult> EditPersonalityType(Guid id, [FromBody] UpdatePersonalityTypeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                model.TypeId = id; // Ensure ID is set from route
                var success = await _personalityTypeService.UpdatePersonalityTypeAsync(model);

                if (success)
                {
                    return Json(new { success = true, message = $"Đã cập nhật loại tính cách {model.TypeCode} thành công!" });
                }
                else
                {
                    return Json(new { success = false, message = "Không tìm thấy loại tính cách hoặc có lỗi xảy ra" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi cập nhật", error = ex.Message });
            }
        }

        [HttpPost]
        [Route("DeletePersonalityType/{id}")]
        public async Task<IActionResult> DeletePersonalityType(Guid id)
        {
            try
            {
                var success = await _personalityTypeService.DeletePersonalityTypeAsync(id);

                if (success)
                {
                    return Json(new { success = true, message = "Đã xóa loại tính cách thành công!" });
                }
                else
                {
                    return Json(new { success = false, message = "Không tìm thấy loại tính cách" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi xóa loại tính cách", error = ex.Message });
            }
        }
    }
}

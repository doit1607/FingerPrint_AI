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
        [ValidateAntiForgeryToken]
        [Route("CreatePersonalityType")]
        public async Task<IActionResult> CreatePersonalityType(CreatePersonalityTypeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }

                var success = await _personalityTypeService.CreatePersonalityTypeAsync(model);

                if (success)
                {
                    TempData["Success"] = $"Đã tạo loại tính cách {model.TypeCode} thành công!";
                    return RedirectToAction("PersonalityTypes");
                }
                else
                {
                    ModelState.AddModelError("", "Mã loại tính cách đã tồn tại hoặc có lỗi xảy ra");
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo loại tính cách");
                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;
                return View(model);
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
                    DevelopmentAdvice = Helper.ConvertJsonArrayToText(personalityType.DevelopmentAdvice),
                    TraitsJson = personalityType.TraitsJson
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
        [ValidateAntiForgeryToken]
        [Route("EditPersonalityType/{id}")]
        public async Task<IActionResult> EditPersonalityType(UpdatePersonalityTypeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }

                var success = await _personalityTypeService.UpdatePersonalityTypeAsync(model);

                if (success)
                {
                    TempData["Success"] = $"Đã cập nhật loại tính cách {model.TypeCode} thành công!";
                    return RedirectToAction("PersonalityTypes");
                }
                else
                {
                    ModelState.AddModelError("", "Không tìm thấy loại tính cách hoặc có lỗi xảy ra");
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật");
                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("DeletePersonalityType")]
        public async Task<IActionResult> DeletePersonalityType(Guid id)
        {
            try
            {
                var success = await _personalityTypeService.DeletePersonalityTypeAsync(id);

                if (success)
                {
                    TempData["Success"] = "Đã xóa loại tính cách thành công!";
                }
                else
                {
                    TempData["Error"] = "Không tìm thấy loại tính cách";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi xóa loại tính cách";
            }

            return RedirectToAction("PersonalityTypes");
        }
    }
}

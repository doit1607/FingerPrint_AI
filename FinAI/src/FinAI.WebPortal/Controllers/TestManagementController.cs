using System.Globalization;
using System.Text;
using CsvHelper;
using FinAI.Infrastructure.Data;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class TestManagementController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly ITestManagementService _testManagementService;
        private readonly IQuestionManagementService _questionManagementService;
        public TestManagementController(FinAIDbContext context, ITestManagementService testManagementService,IQuestionManagementService questionManagementService)
        {
            _context = context;
            _testManagementService = testManagementService;
            _questionManagementService = questionManagementService;
        }

        [Route("Tests")]
        public async Task<IActionResult> Tests(int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            var model = await _testManagementService.GetTestsAsync(page, 12, searchTerm, categoryFilter);
            return View(model);
        }

        [HttpGet]
        [Route("Tests/Details/{id}")]
        public async Task<IActionResult> TestDetail(Guid id, int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            try
            {
                var model = await _testManagementService.GetTestDetailAsync(id, page, 20, searchTerm, categoryFilter);
                if (model == null)
                    return NotFound();

                return View("TestDetail", model);
            }
            catch (Exception)
            {
                return RedirectToAction("Tests");
            }
        }

        [HttpGet]
        [Route("GetAllTests")]
        public async Task<IActionResult> GetAllTests(int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            var model = await _testManagementService.GetTestsAsync(page, 12, searchTerm, categoryFilter);
            return Json(new { success = true, data = model });
        }

        [HttpPost]
        [Route("CreateTest")]
        public async Task<IActionResult> CreateTest([FromBody] CreateTestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + string.Join(", ", errors) });
                }

                var result = await _testManagementService.CreateTestAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Tạo bài test thành công!" : "Không thể tạo bài test."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPut]
        [Route("Tests/Update/{id}")]
        public async Task<IActionResult> UpdateTest(Guid id, [FromBody] UpdateTestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + string.Join(", ", errors) });
                }

                model.Id = id;
                var result = await _testManagementService.UpdateTestAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Cập nhật bài test thành công!" : "Không thể cập nhật bài test."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpDelete]
        [Route("Tests/Delete/{id}")]
        public async Task<IActionResult> DeleteTest(Guid id)
        {
            try
            {
                var result = await _testManagementService.DeleteTestAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã xóa bài test thành công!" : "Không thể xóa bài test."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Tests/ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleTestStatus(Guid id)
        {
            try
            {
                var result = await _testManagementService.ToggleTestStatusAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã thay đổi trạng thái thành công!" : "Không thể thay đổi trạng thái."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Tests/GetTest/{id}")]
        public async Task<IActionResult> GetTest(Guid id)
        {
            try
            {
                var test = await _testManagementService.GetTestByIdAsync(id);
                if (test == null)
                    return Json(new { success = false, message = "Không tìm thấy bài test" });

                return Json(new { success = true, data = test });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Tests/GetTestCategories")]
        public async Task<IActionResult> GetTestCategories()
        {
            try
            {
                var categories = await _testManagementService.GetTestCategoriesAsync();
                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Questions/Get/{id}")]
        public async Task<IActionResult> GetQuestion(Guid id)
        {
            try
            {
                var question = await _questionManagementService.GetQuestionByIdAsync(id);
                if (question == null)
                    return Json(new { success = false, message = "Không tìm thấy câu hỏi" });

                return Json(new { success = true, data = question });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Questions/Create")]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                var questionId = await _questionManagementService.CreateQuestionAsync(model);
                return Json(new
                {
                    success = questionId != Guid.Empty,
                    questionId,
                    message = questionId != Guid.Empty ? "Tạo câu hỏi thành công!" : "Không thể tạo câu hỏi."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPut]
        [Route("Questions/Update/{id}")]
        public async Task<IActionResult> UpdateQuestion(Guid id, [FromBody] UpdateQuestionViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, message = "Dữ liệu gửi lên không hợp lệ (Model is null)." });
                }

                if (!ModelState.IsValid)
                {
                    var errors = string.Join("; ", ModelState.Values
                                           .SelectMany(x => x.Errors)
                                           .Select(x => x.ErrorMessage));
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + errors });
                }

                model.QuestionId = id;



                var result = await _questionManagementService.UpdateQuestionAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Cập nhật câu hỏi thành công!" : "Không thể cập nhật câu hỏi."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi Server: {ex.Message}" });
            }
        }

        [HttpDelete]
        [Route("Questions/Delete/{id}")]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            try
            {
                var result = await _questionManagementService.DeleteQuestionAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã xóa câu hỏi!" : "Không thể xóa câu hỏi."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Questions/ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleQuestionStatus(Guid id)
        {
            try
            {
                var result = await _questionManagementService.ToggleQuestionStatusAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã thay đổi trạng thái!" : "Không thể thay đổi trạng thái."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // Replace the previous GetQuestions method with this one.
        [HttpGet]
        [Route("Tests/GetQuestions/{id}")]
        public async Task<IActionResult> GetQuestions(Guid id)
        {
            try
            {
                var questions = await _questionManagementService.GetQuestionsByTestIdAsync(id);
                return Json(new { success = true, data = questions });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi tải câu hỏi" });
            }
        }

        [HttpGet]
        [Route("Tests/DownloadCsvTemplate")]
        public IActionResult DownloadCsvTemplate()
        {
            var csv =
                "QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionB,OptionC,OptionD,OptionValueA,OptionValueB,OptionValueC,OptionValueD,PointValueA,PointValueB,PointValueC,PointValueD,ScoreDimensionA,ScoreDimensionB,ScoreDimensionC,ScoreDimensionD\r\n" +
                "Bạn là người Thanh Hóa?,SingleChoice,true,VARK,A,B,C,D,V,A,R,K,1,1,1,1,V,A,R,K\r\n" +
                "Nói rằng mình là người Thanh Hóa?,SingleChoice,true,VARK,A,B,C,D,V,A,R,K,1,1,1,1,V,A,R,K";

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv))
                .ToArray();

            return File(bytes, "text/csv", "template_import_questions.csv");
        }

        [HttpPost]
        [Route("Tests/Questions/ImportQuestions")]
        public async Task<IActionResult> ImportQuestions(Guid testId)
        {
            try
            {
                var file = Request.Form.Files.FirstOrDefault();
                if (file == null || file.Length == 0)
                    return Json(new { success = false, message = "Vui lòng chọn file hợp lệ." });

                var oldQuestions = await _context.Questions
                    .Where(q => q.TestId == testId)
                    .Include(q => q.AnswerOptions)
                    .ToListAsync();

                if (oldQuestions.Any())
                {
                    var oldOptions = oldQuestions.SelectMany(q => q.AnswerOptions).ToList();
                    _context.AnswerOptions.RemoveRange(oldOptions);
                    _context.Questions.RemoveRange(oldQuestions);
                    await _context.SaveChangesAsync();
                }

                // Đọc file CSV bằng CsvHelper
                var questions = new List<CreateQuestionViewModel>();
                int displayOrder = 1;
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;
                    using (var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        csv.Read();
                        csv.ReadHeader();
                        while (csv.Read())
                        {
                            var answerOptions = new List<CreateAnswerOptionViewModel>();
                            for (int i = 0; i < 4; i++)
                            {
                                var optionText = csv.GetField($"Option{(char)('A' + i)}");
                                if (!string.IsNullOrWhiteSpace(optionText))
                                {
                                    answerOptions.Add(new CreateAnswerOptionViewModel
                                    {
                                        OptionText = optionText.Trim(),
                                        OptionValue = csv.GetField($"OptionValue{(char)('A' + i)}")?.Trim(),
                                        PointValue = int.TryParse(csv.GetField($"PointValue{(char)('A' + i)}"), out var pv) ? pv : 0,
                                        ScoreDimension = csv.GetField($"ScoreDimension{(char)('A' + i)}")?.Trim(),
                                        DisplayOrder = i + 1
                                    });
                                }
                            }
                            if (!answerOptions.Any())
                                continue;

                            questions.Add(new CreateQuestionViewModel
                            {
                                TestId = testId,
                                QuestionText = csv.GetField("QuestionText")?.Trim() ?? string.Empty,
                                QuestionType = csv.GetField("QuestionType")?.Trim() ?? "SingleChoice",
                                IsRequired = csv.GetField("IsRequired")?.Trim().ToLower() == "true",
                                QuestionCategory = csv.GetField("QuestionCategory")?.Trim(),
                                AnswerOptions = answerOptions,
                                DisplayOrder = displayOrder
                            });
                            displayOrder++;
                        }
                    }
                }

                foreach (var q in questions)
                {
                    await _questionManagementService.CreateQuestionAsync(q);
                }

                return Json(new
                {
                    success = true,
                    message = $"Đã import {questions.Count} câu hỏi thành công!"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi import: " + ex.Message
                });
            }
        }

        // =====================================================
        // TEST CATEGORY MANAGEMENT
        // =====================================================

        [HttpGet]
        [Route("GetTestCategoriesManagement")]
        public async Task<IActionResult> GetTestCategoriesManagement()
        {
            try
            {
                var categories = await _context.TestCategories
                    .OrderBy(c => c.DisplayOrder)
                    .ThenBy(c => c.CategoryName)
                    .Select(c => new
                    {
                        c.CategoryId,
                        c.CategoryName,
                        c.CategoryCode,
                        c.Description,
                        c.DisplayOrder,
                        c.IsActive,
                        TestCount = c.Tests.Count
                    })
                    .ToListAsync();

                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("CreateTestCategory")]
        public async Task<IActionResult> CreateTestCategory([FromBody] TestCategoryViewModel model)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

                if (string.IsNullOrWhiteSpace(model.CategoryName))
                    return Json(new { success = false, message = "Tên danh mục không được để trống" });

                // Check if code already exists
                var codeExists = await _context.TestCategories
                    .AnyAsync(c => c.CategoryCode == model.CategoryCode);

                if (codeExists)
                    return Json(new { success = false, message = "Mã danh mục đã tồn tại" });

                var category = new Infrastructure.Models.TestCategory
                {
                    CategoryId = Guid.NewGuid(),
                    CategoryName = model.CategoryName,
                    CategoryCode = model.CategoryCode,
                    Description = model.Description,
                    DisplayOrder = model.DisplayOrder,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.TestCategories.Add(category);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Tạo danh mục thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("UpdateTestCategory")]
        public async Task<IActionResult> UpdateTestCategory([FromBody] TestCategoryViewModel model)
        {
            try
            {
                if (model == null || model.CategoryId == Guid.Empty)
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

                var category = await _context.TestCategories
                    .FindAsync(model.CategoryId);

                if (category == null)
                    return Json(new { success = false, message = "Không tìm thấy danh mục" });

                // Check if code already exists (excluding current category)
                var codeExists = await _context.TestCategories
                    .AnyAsync(c => c.CategoryCode == model.CategoryCode && c.CategoryId != model.CategoryId);

                if (codeExists)
                    return Json(new { success = false, message = "Mã danh mục đã tồn tại" });

                category.CategoryName = model.CategoryName;
                category.CategoryCode = model.CategoryCode;
                category.Description = model.Description;
                category.DisplayOrder = model.DisplayOrder;
                category.IsActive = model.IsActive;
                category.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật danh mục thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("DeleteTestCategory/{id}")]
        public async Task<IActionResult> DeleteTestCategory(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return Json(new { success = false, message = "ID không hợp lệ" });

                var category = await _context.TestCategories
                    .Include(c => c.Tests)
                    .FirstOrDefaultAsync(c => c.CategoryId == id);

                if (category == null)
                    return Json(new { success = false, message = "Không tìm thấy danh mục" });

                // Check if category has tests
                if (category.Tests.Any())
                    return Json(new { success = false, message = "Không thể xóa danh mục có test" });

                _context.TestCategories.Remove(category);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Xóa danh mục thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }
    }
}

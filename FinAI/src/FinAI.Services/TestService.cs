using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace FinAI.Services
{
    public class TestService : ITestService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<TestService> _logger;

        public TestService(FinAIDbContext context, ILogger<TestService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TestManagementViewModel> GetTestsAsync(
            int page,
            int pageSize,
            string searchTerm,
            string categoryFilter,
            string statusFilter,
            string difficultyFilter)
        {
            try
            {
                var query = _context.Tests
                    .Include(t => t.Category)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(t =>
                        t.TestName.ToLower().Contains(searchTerm) ||
                        (t.Description != null && t.Description.ToLower().Contains(searchTerm)));
                }

                if (categoryFilter != "All")
                {
                    query = query.Where(t => t.Category.CategoryName == categoryFilter);
                }

                if (statusFilter != "All")
                {
                    if (statusFilter == "Active")
                    {
                        query = query.Where(t => t.IsActive);
                    }
                    else if (statusFilter == "Draft")
                    {
                        query = query.Where(t => !t.IsActive);
                    }
                }

                var totalTests = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalTests / (double)pageSize);

                // Lấy dữ liệu test trước
                var testData = await query
                    .OrderByDescending(t => t.UpdatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(t => new
                    {
                        t.TestId,
                        t.TestName,
                        Description = t.Description ?? "",
                        CategoryName = t.Category.CategoryName,
                        t.IsActive,
                        t.TotalQuestions,
                        DurationMinutes = t.DurationMinutes ?? 0,
                        t.CreatedAt,
                        t.UpdatedAt
                    })
                    .ToListAsync();

                // Lấy thống kê sessions một lần cho tất cả tests
                var testIds = testData.Select(t => t.TestId).ToList();
                var sessionStats = await _context.TestSessions
                    .Where(ts => testIds.Contains(ts.TestId))
                    .GroupBy(ts => ts.TestId)
                    .Select(g => new
                    {
                        TestId = g.Key,
                        TotalSessions = g.Count(),
                        CompletedSessions = g.Count(ts => ts.IsCompleted)
                    })
                    .ToListAsync();

                // Map sang TestViewModel và tính toán completion rate
                var tests = testData.Select(t =>
                {
                    var stats = sessionStats.FirstOrDefault(s => s.TestId == t.TestId);
                    var totalSessions = stats?.TotalSessions ?? 0;
                    var completedSessions = stats?.CompletedSessions ?? 0;
                    var completionRate = totalSessions > 0
                        ? Math.Round((decimal)completedSessions / totalSessions * 100, 0)
                        : 0;

                    return new TestViewModel
                    {
                        Id = t.TestId,
                        Title = t.TestName,
                        Description = t.Description,
                        Category = t.CategoryName,
                        Status = t.IsActive ? "Active" : "Draft",
                        Difficulty = "Medium",
                        QuestionCount = t.TotalQuestions,
                        Duration = t.DurationMinutes,
                        TotalAttempts = totalSessions,
                        CompletionRate = completionRate,
                        CreatedAt = t.CreatedAt,
                        UpdatedAt = t.UpdatedAt,
                        CreatedBy = "Admin"
                    };
                }).ToList();

                return new TestManagementViewModel
                {
                    Tests = tests,
                    TotalTests = totalTests,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize,
                    SearchTerm = searchTerm ?? "",
                    CategoryFilter = categoryFilter,
                    StatusFilter = statusFilter,
                    DifficultyFilter = difficultyFilter
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tests from database");
                throw;
            }
        }

        public async Task<TestViewModel?> GetTestByIdAsync(int id)
        {
            try
            {
                var test = await _context.Tests
                    .Include(t => t.Category)
                    .FirstOrDefaultAsync(t => t.TestId == id);

                if (test == null) return null;

                var totalSessions = await _context.TestSessions.CountAsync(ts => ts.TestId == test.TestId);
                var completedSessions = await _context.TestSessions.CountAsync(ts => ts.TestId == test.TestId && ts.IsCompleted);
                var completionRate = totalSessions > 0
                    ? Math.Round((decimal)completedSessions / totalSessions * 100, 0)
                    : 0;

                return new TestViewModel
                {
                    Id = test.TestId,
                    Title = test.TestName,
                    Description = test.Description ?? "",
                    Category = test.Category.CategoryName,
                    Status = test.IsActive ? "Active" : "Draft",
                    Difficulty = "Medium",
                    QuestionCount = test.TotalQuestions,
                    Duration = test.DurationMinutes ?? 0,
                    TotalAttempts = totalSessions,
                    CompletionRate = completionRate,
                    CreatedAt = test.CreatedAt,
                    UpdatedAt = test.UpdatedAt,
                    CreatedBy = "Admin",
                    Instructions = test.Instructions // Thêm dòng này
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test by id: {Id}", id);
                return null;
            }
        }

        public async Task<bool> CreateTestAsync(CreateTestViewModel model)
        {
            try
            {
                var category = await _context.TestCategories
                    .FirstOrDefaultAsync(c => c.CategoryName == model.Category);

                if (category == null)
                {
                    _logger.LogWarning("Category not found: {Category}", model.Category);
                    return false;
                }

                var test = new Test
                {
                    CategoryId = category.CategoryId,
                    TestName = model.Title,
                    TestSlug = GenerateSlug(model.Title),
                    Description = model.Description,
                    Instructions = model.Instructions,
                    DurationMinutes = model.Duration,
                    TotalQuestions = 0, // ✅ Mặc định là 0, sẽ tự động cập nhật khi thêm câu hỏi
                    PassingScore = null,
                    IsActive = model.Status == "Active",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Tests.Add(test);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new test: {Title} with ID: {TestId}", model.Title, test.TestId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating test");
                return false;
            }
        }

        public async Task<bool> UpdateTestAsync(UpdateTestViewModel model)
        {
            try
            {
                var test = await _context.Tests.FindAsync(model.Id);
                if (test == null) return false;


                // ✅ ĐÚNG - Mapping theo entity Test thực tế:
                test.TestName = model.Title;  // Test.TestName thay vì Title
                test.Description = model.Description;
                test.Instructions = model.Instructions;
                test.DurationMinutes = model.Duration;  // Test.DurationMinutes thay vì Duration
                test.IsActive = model.Status == "Active";  // Test.IsActive thay vì Status
                test.UpdatedAt = DateTime.UtcNow;

                // Cập nhật Category nếu thay đổi
                if (!string.IsNullOrEmpty(model.Category))
                {
                    var category = await _context.TestCategories
                        .FirstOrDefaultAsync(c => c.CategoryName == model.Category);

                    if (category != null)
                    {
                        test.CategoryId = category.CategoryId;
                    }
                }

                // ✅ TỰ ĐỘNG CẬP NHẬT TotalQuestions - Sửa tên DbSet
                test.TotalQuestions = await _context.Questions  // Đổi từ TestQuestions → Questions
                    .Where(q => q.TestId == model.Id && q.IsActive)
                    .CountAsync();

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated test: {Id} - {Title}", model.Id, model.Title);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating test: {Id}", model.Id);
                return false;
            }
        }

        public async Task<bool> DeleteTestAsync(int id)
        {
            try
            {
                var test = await _context.Tests.FindAsync(id);
                if (test == null)
                {
                    _logger.LogWarning("Test not found for deletion: {Id}", id);
                    return false;
                }

                _context.Tests.Remove(test);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted test: {Id} - {Title}", id, test.TestName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting test");
                return false;
            }
        }

        public async Task<bool> ToggleTestStatusAsync(int id)
        {
            try
            {
                var test = await _context.Tests.FindAsync(id);
                if (test == null)
                {
                    _logger.LogWarning("Test not found for status toggle: {Id}", id);
                    return false;
                }

                test.IsActive = !test.IsActive;
                test.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Toggled test status: {Id} - New Status: {Status}",
                    id, test.IsActive ? "Active" : "Draft");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling test status");
                return false;
            }
        }

        private string GenerateSlug(string title)
        {
            return title.ToLower()
                .Replace(" ", "-")
                .Replace("á", "a").Replace("à", "a").Replace("ả", "a").Replace("ã", "a").Replace("ạ", "a")
                .Replace("ă", "a").Replace("Ắ", "a").Replace("ằ", "a").Replace("ẳ", "a").Replace("ẵ", "a").Replace("ặ", "a")
                .Replace("â", "a").Replace("Ấ", "a").Replace("ầ", "a").Replace("ẩ", "a").Replace("ẫ", "a").Replace("ậ", "a")
                .Replace("đ", "d")
                .Replace("é", "e").Replace("è", "e").Replace("ẻ", "e").Replace("ẽ", "e").Replace("ẹ", "e")
                .Replace("ê", "e").Replace("ế", "e").Replace("ề", "e").Replace("ể", "e").Replace("ễ", "e").Replace("ệ", "e")
                .Replace("í", "i").Replace("ì", "i").Replace("ỉ", "i").Replace("ĩ", "i").Replace("ị", "i")
                .Replace("ó", "o").Replace("ò", "o").Replace("ỏ", "o").Replace("õ", "o").Replace("ọ", "o")
                .Replace("ô", "o").Replace("ố", "o").Replace("ồ", "o").Replace("ổ", "o").Replace("ỗ", "o").Replace("ộ", "o")
                .Replace("ơ", "o").Replace("ớ", "o").Replace("ờ", "o").Replace("ở", "o").Replace("ỡ", "o").Replace("ợ", "o")
                .Replace("ú", "u").Replace("ù", "u").Replace("ủ", "u").Replace("ũ", "u").Replace("ị", "u")
                .Replace("ư", "u").Replace("ứ", "u").Replace("ừ", "u").Replace("ử", "u").Replace("ữ", "u").Replace("ự", "u")
                .Replace("ý", "y").Replace("ỳ", "y").Replace("ỷ", "y").Replace("ỹ", "y").Replace("ỵ", "y");
        }

        public async Task<TestDetailViewModel?> GetTestDetailAsync(
            int testId,
            int page,
            int pageSize,
            string searchTerm,
            string categoryFilter)
        {
            try
            {
                var test = await _context.Tests
                    .Include(t => t.Category)
                    .FirstOrDefaultAsync(t => t.TestId == testId);

                if (test == null) return null;

                // Lấy questions với filter
                var questionsQuery = _context.Questions
                    .Where(q => q.TestId == testId)
                    .Include(q => q.AnswerOptions.OrderBy(a => a.DisplayOrder))
                    .AsQueryable();

                // Apply search filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    questionsQuery = questionsQuery.Where(q =>
                        q.QuestionText.ToLower().Contains(searchTerm) ||
                        (q.QuestionCategory != null && q.QuestionCategory.ToLower().Contains(searchTerm)));
                }

                // Apply category filter
                if (categoryFilter != "All")
                {
                    questionsQuery = questionsQuery.Where(q => q.QuestionCategory == categoryFilter);
                }

                var totalQuestions = await questionsQuery.CountAsync();
                var totalPages = (int)Math.Ceiling(totalQuestions / (double)pageSize);

                var questions = await questionsQuery
                    .OrderBy(q => q.DisplayOrder)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(q => new QuestionDetailViewModel
                    {
                        QuestionId = q.QuestionId,
                        QuestionText = q.QuestionText,
                        QuestionType = q.QuestionType,
                        QuestionCategory = q.QuestionCategory,
                        ImageUrl = q.ImageUrl,
                        DisplayOrder = q.DisplayOrder,
                        IsRequired = q.IsRequired,
                        IsActive = q.IsActive,
                        CreatedAt = q.CreatedAt,
                        AnswerOptions = q.AnswerOptions.Select(a => new AnswerOptionViewModel
                        {
                            OptionId = a.OptionId,
                            OptionText = a.OptionText,
                            OptionValue = a.OptionValue,
                            PointValue = a.PointValue,
                            ScoreDimension = a.ScoreDimension,
                            ImageUrl = a.ImageUrl,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .ToListAsync();

                // Calculate stats
                var totalSessions = await _context.TestSessions.CountAsync(ts => ts.TestId == testId);
                var completedSessions = await _context.TestSessions.CountAsync(ts => ts.TestId == testId && ts.IsCompleted);
                var completionRate = totalSessions > 0
                    ? Math.Round((decimal)completedSessions / totalSessions * 100, 0)
                    : 0;

                return new TestDetailViewModel
                {
                    TestId = test.TestId,
                    TestName = test.TestName,
                    Description = test.Description,
                    CategoryName = test.Category.CategoryName,
                    TotalQuestions = test.TotalQuestions,
                    DurationMinutes = test.DurationMinutes,
                    IsActive = test.IsActive,
                    CreatedAt = test.CreatedAt,
                    UpdatedAt = test.UpdatedAt,
                    TotalAttempts = totalSessions,
                    CompletionRate = completionRate,
                    Questions = questions,
                    SearchTerm = searchTerm ?? "",
                    CategoryFilter = categoryFilter,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test detail: {TestId}", testId);
                return null;
            }
        }

        // Thêm method này vào class TestManagementService

        public async Task<List<TestCategoryViewModel>> GetCategoriesAsync()
        {
            try
            {
                var categories = await _context.TestCategories
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.DisplayOrder)
                    .Select(c => new TestCategoryViewModel
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName,
                        CategoryCode = c.CategoryCode,
                        Description = c.Description,
                        Icon = c.Icon,
                        IsActive = c.IsActive
                    })
                    .ToListAsync();

                return categories;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test categories");
                return new List<TestCategoryViewModel>();
            }
        }


        public async Task<QuestionDetailViewModel?> GetQuestionByIdAsync(int questionId)
        {
            try
            {
                var question = await _context.Questions
                    .Include(q => q.AnswerOptions.OrderBy(a => a.DisplayOrder))
                    .FirstOrDefaultAsync(q => q.QuestionId == questionId);

                if (question == null) return null;

                return new QuestionDetailViewModel
                {
                    QuestionId = question.QuestionId,
                    QuestionText = question.QuestionText,
                    QuestionType = question.QuestionType,
                    QuestionCategory = question.QuestionCategory,
                    ImageUrl = question.ImageUrl,
                    DisplayOrder = question.DisplayOrder,
                    IsRequired = question.IsRequired,
                    IsActive = question.IsActive,
                    CreatedAt = question.CreatedAt,
                    AnswerOptions = question.AnswerOptions.Select(a => new AnswerOptionViewModel
                    {
                        OptionId = a.OptionId,
                        OptionText = a.OptionText,
                        OptionValue = a.OptionValue,
                        PointValue = a.PointValue,
                        ScoreDimension = a.ScoreDimension,
                        ImageUrl = a.ImageUrl,
                        DisplayOrder = a.DisplayOrder
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting question by id: {QuestionId}", questionId);
                return null;
            }
        }

        public async Task<int> CreateQuestionAsync(CreateQuestionViewModel model)
        {
            try
            {
                // Kiểm tra test tồn tại
                var test = await _context.Tests.FindAsync(model.TestId);
                if (test == null)
                {
                    _logger.LogWarning("Test not found: {TestId}", model.TestId);
                    return 0;
                }

                // Lấy display order cao nhất
                var maxOrder = await _context.Questions
                    .Where(q => q.TestId == model.TestId)
                    .MaxAsync(q => (int?)q.DisplayOrder) ?? 0;

                var question = new Question
                {
                    TestId = model.TestId,
                    QuestionText = model.QuestionText,
                    QuestionType = model.QuestionType,
                    QuestionCategory = model.QuestionCategory,
                    ImageUrl = model.ImageUrl,
                    DisplayOrder = model.DisplayOrder > 0 ? model.DisplayOrder : maxOrder + 1,
                    IsRequired = model.IsRequired,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Questions.Add(question);
                await _context.SaveChangesAsync();

                // Thêm answer options
                if (model.AnswerOptions.Any())
                {
                    var answerOptions = model.AnswerOptions.Select((opt, index) => new AnswerOption
                    {
                        QuestionId = question.QuestionId,
                        OptionText = opt.OptionText,
                        OptionValue = opt.OptionValue,
                        PointValue = opt.PointValue,
                        ScoreDimension = opt.ScoreDimension,
                        ImageUrl = opt.ImageUrl,
                        DisplayOrder = opt.DisplayOrder > 0 ? opt.DisplayOrder : index + 1,
                        CreatedAt = DateTime.UtcNow
                    }).ToList();

                    _context.AnswerOptions.AddRange(answerOptions);
                    await _context.SaveChangesAsync();
                }

                // Cập nhật TotalQuestions của Test
                test.TotalQuestions = await _context.Questions.CountAsync(q => q.TestId == model.TestId && q.IsActive);
                test.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created question {QuestionId} for test {TestId}", question.QuestionId, model.TestId);
                return question.QuestionId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating question");
                return 0;
            }
        }

        public async Task<bool> UpdateQuestionAsync(UpdateQuestionViewModel model)
        {
            try
            {
                var question = await _context.Questions
                    .Include(q => q.AnswerOptions)
                    .FirstOrDefaultAsync(q => q.QuestionId == model.QuestionId);

                if (question == null)
                {
                    _logger.LogWarning("Question not found: {QuestionId}", model.QuestionId);
                    return false;
                }

                // Cập nhật thông tin câu hỏi
                question.QuestionText = model.QuestionText;
                question.QuestionType = model.QuestionType;
                question.QuestionCategory = model.QuestionCategory;
                question.ImageUrl = model.ImageUrl;
                question.DisplayOrder = model.DisplayOrder;
                question.IsRequired = model.IsRequired;
                question.IsActive = model.IsActive;
                question.UpdatedAt = DateTime.UtcNow;

                // Xử lý answer options
                var existingOptionIds = question.AnswerOptions.Select(a => a.OptionId).ToList();
                var updatedOptionIds = model.AnswerOptions.Where(a => a.OptionId.HasValue).Select(a => a.OptionId!.Value).ToList();

                // Xóa các options không còn trong danh sách mới
                var optionsToDelete = question.AnswerOptions.Where(a => !updatedOptionIds.Contains(a.OptionId)).ToList();
                _context.AnswerOptions.RemoveRange(optionsToDelete);

                // Cập nhật và thêm mới options
                foreach (var optModel in model.AnswerOptions)
                {
                    if (optModel.OptionId.HasValue && existingOptionIds.Contains(optModel.OptionId.Value))
                    {
                        // Cập nhật option hiện có
                        var existingOption = question.AnswerOptions.First(a => a.OptionId == optModel.OptionId.Value);
                        existingOption.OptionText = optModel.OptionText;
                        existingOption.OptionValue = optModel.OptionValue;
                        existingOption.PointValue = optModel.PointValue;
                        existingOption.ScoreDimension = optModel.ScoreDimension;
                        existingOption.ImageUrl = optModel.ImageUrl;
                        existingOption.DisplayOrder = optModel.DisplayOrder;
                    }
                    else
                    {
                        // Thêm option mới
                        var newOption = new AnswerOption
                        {
                            QuestionId = question.QuestionId,
                            OptionText = optModel.OptionText,
                            OptionValue = optModel.OptionValue,
                            PointValue = optModel.PointValue,
                            ScoreDimension = optModel.ScoreDimension,
                            ImageUrl = optModel.ImageUrl,
                            DisplayOrder = optModel.DisplayOrder,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.AnswerOptions.Add(newOption);
                    }
                }

                await _context.SaveChangesAsync();

                // Cập nhật TotalQuestions của Test
                var test = await _context.Tests.FindAsync(question.TestId);
                if (test != null)
                {
                    test.TotalQuestions = await _context.Questions.CountAsync(q => q.TestId == question.TestId && q.IsActive);
                    test.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                _logger.LogInformation("Updated question: {QuestionId}", model.QuestionId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating question");
                return false;
            }
        }

        public async Task<bool> DeleteQuestionAsync(int questionId)
        {
            try
            {
                var question = await _context.Questions
                    .Include(q => q.AnswerOptions)
                    .FirstOrDefaultAsync(q => q.QuestionId == questionId);

                if (question == null)
                {
                    _logger.LogWarning("Question not found for deletion: {QuestionId}", questionId);
                    return false;
                }

                var testId = question.TestId;

                // Xóa answer options trước
                _context.AnswerOptions.RemoveRange(question.AnswerOptions);

                // Xóa question
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();

                // Cập nhật TotalQuestions của Test
                var test = await _context.Tests.FindAsync(testId);
                if (test != null)
                {
                    test.TotalQuestions = await _context.Questions.CountAsync(q => q.TestId == testId && q.IsActive);
                    test.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                _logger.LogInformation("Deleted question: {QuestionId}", questionId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting question");
                return false;
            }
        }


        public async Task<bool> ToggleQuestionStatusAsync(int questionId)
        {
            try
            {
                var question = await _context.Questions.FindAsync(questionId);
                if (question == null)
                {
                    _logger.LogWarning("Question not found for status toggle: {QuestionId}", questionId);
                    return false;
                }

                question.IsActive = !question.IsActive;
                question.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Cập nhật TotalQuestions của Test
                var test = await _context.Tests.FindAsync(question.TestId);
                if (test != null)
                {
                    test.TotalQuestions = await _context.Questions.CountAsync(q => q.TestId == question.TestId && q.IsActive);
                    test.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                _logger.LogInformation("Toggled question status: {QuestionId} - New Status: {Status}",
                    questionId, question.IsActive ? "Active" : "Inactive");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling question status");
                return false;
            }
        }

        public async Task<List<QuestionDetailViewModel>> GetQuestionsByTestIdAsync(int testId)
        {
            try
            {
                var questions = await _context.Questions
                    .Where(q => q.TestId == testId && q.IsActive) // ✅ Giữ filter IsActive
                    .Include(q => q.AnswerOptions.Where(a => a.DisplayOrder > 0).OrderBy(a => a.DisplayOrder))
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new QuestionDetailViewModel
                    {
                        QuestionId = q.QuestionId,
                        QuestionText = q.QuestionText,
                        QuestionType = q.QuestionType,
                        QuestionCategory = q.QuestionCategory,
                        ImageUrl = q.ImageUrl,
                        DisplayOrder = q.DisplayOrder,
                        IsRequired = q.IsRequired,
                        IsActive = q.IsActive,
                        CreatedAt = q.CreatedAt,
                        AnswerOptions = q.AnswerOptions.Select(a => new AnswerOptionViewModel
                        {
                            OptionId = a.OptionId,
                            OptionText = a.OptionText,
                            OptionValue = a.OptionValue,
                            PointValue = a.PointValue,
                            ScoreDimension = a.ScoreDimension,
                            ImageUrl = a.ImageUrl,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .ToListAsync();

                if (questions.Count == 0)
                {
                    _logger.LogWarning("No active questions found for test {TestId}. Check database.", testId);
                }
                else
                {
                    _logger.LogInformation("Retrieved {Count} active questions for test {TestId}", questions.Count, testId);
                }

                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting questions for test: {TestId}", testId);
                return new List<QuestionDetailViewModel>();
            }
        }

        // ✅ THÊM method mới cho ADMIN - Lấy tất cả questions
        public async Task<List<QuestionDetailViewModel>> GetAllQuestionsByTestIdAsync(int testId, bool includeInactive = true)
        {
            try
            {
                var query = _context.Questions.Where(q => q.TestId == testId);

                if (!includeInactive)
                {
                    query = query.Where(q => q.IsActive);
                }

                var questions = await query
                    .Include(q => q.AnswerOptions.OrderBy(a => a.DisplayOrder))
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new QuestionDetailViewModel
                    {
                        QuestionId = q.QuestionId,
                        QuestionText = q.QuestionText,
                        QuestionType = q.QuestionType,
                        QuestionCategory = q.QuestionCategory,
                        ImageUrl = q.ImageUrl,
                        DisplayOrder = q.DisplayOrder,
                        IsRequired = q.IsRequired,
                        IsActive = q.IsActive,
                        CreatedAt = q.CreatedAt,
                        AnswerOptions = q.AnswerOptions.Select(a => new AnswerOptionViewModel
                        {
                            OptionId = a.OptionId,
                            OptionText = a.OptionText,
                            OptionValue = a.OptionValue,
                            PointValue = a.PointValue,
                            ScoreDimension = a.ScoreDimension,
                            ImageUrl = a.ImageUrl,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} questions (includeInactive: {IncludeInactive}) for test {TestId}",
                    questions.Count, includeInactive, testId);
                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all questions for test: {TestId}", testId);
                return new List<QuestionDetailViewModel>();
            }
        }

        #region PersonalityType Management

        public async Task<PersonalityTypeManagementViewModel> GetPersonalityTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            int? categoryFilter = null)
        {
            try
            {
                var query = _context.PersonalityTypes
                    .Include(p => p.Category)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(p =>
                        p.TypeCode.Contains(searchTerm) ||
                        p.TypeName.Contains(searchTerm) ||
                        (p.TypeNickname != null && p.TypeNickname.Contains(searchTerm)));
                }

                if (categoryFilter.HasValue)
                {
                    query = query.Where(p => p.CategoryId == categoryFilter.Value);
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var personalityTypes = await query
                    .OrderBy(p => p.TypeCode)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PersonalityTypeViewModel
                    {
                        TypeId = p.TypeId,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        TypeCode = p.TypeCode,
                        TypeName = p.TypeName,
                        TypeNickname = p.TypeNickname,
                        Description = p.Description,
                        Strengths = p.Strengths,
                        Weaknesses = p.Weaknesses,
                        CareerPaths = p.CareerPaths,
                        FamousPersons = p.FamousPersons,
                        IconClass = p.IconClass,
                        ColorCode = p.ColorCode,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt
                    })
                    .ToListAsync();

                var categories = await _context.TestCategories
                    .Select(c => new TestCategoryViewModel
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName
                    })
                    .ToListAsync();

                return new PersonalityTypeManagementViewModel
                {
                    PersonalityTypes = personalityTypes,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize,
                    SearchTerm = searchTerm,
                    CategoryFilter = categoryFilter,
                    Categories = categories
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting personality types");
                throw;
            }
        }

        public async Task<PersonalityTypeViewModel?> GetPersonalityTypeByIdAsync(int id)
        {
            try
            {
                return await _context.PersonalityTypes
                    .Include(p => p.Category)
                    .Where(p => p.TypeId == id)
                    .Select(p => new PersonalityTypeViewModel
                    {
                        TypeId = p.TypeId,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        TypeCode = p.TypeCode,
                        TypeName = p.TypeName,
                        TypeNickname = p.TypeNickname,
                        Description = p.Description,
                        Strengths = p.Strengths,
                        Weaknesses = p.Weaknesses,
                        CareerPaths = p.CareerPaths,
                        FamousPersons = p.FamousPersons,
                        IconClass = p.IconClass,
                        ColorCode = p.ColorCode,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting personality type by id: {Id}", id);
                return null;
            }
        }

        public async Task<bool> CreatePersonalityTypeAsync(CreatePersonalityTypeViewModel model)
        {
            try
            {
                // Check if TypeCode already exists
                var exists = await _context.PersonalityTypes
                    .AnyAsync(p => p.TypeCode == model.TypeCode);

                if (exists)
                {
                    _logger.LogWarning("Personality type with code {TypeCode} already exists", model.TypeCode);
                    return false;
                }

                var personalityType = new PersonalityType
                {
                    CategoryId = model.CategoryId,
                    TypeCode = model.TypeCode.ToUpperInvariant(), // INTJ, ESFP, etc.
                    TypeName = model.TypeName,
                    TypeNickname = model.TypeNickname,
                    Description = model.Description,
                    Strengths = ConvertTextToJsonArray(model.StrengthsText),
                    Weaknesses = ConvertTextToJsonArray(model.WeaknessesText),
                    CareerPaths = ConvertTextToJsonArray(model.CareerPathsText),
                    FamousPersons = ConvertTextToJsonArray(model.FamousPersonsText),
                    IconClass = model.IconClass,
                    ColorCode = model.ColorCode,
                    ImageUrl = model.ImageUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.PersonalityTypes.Add(personalityType);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created personality type: {TypeCode}", model.TypeCode);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating personality type");
                return false;
            }
        }

        public async Task<bool> UpdatePersonalityTypeAsync(UpdatePersonalityTypeViewModel model)
        {
            try
            {
                var personalityType = await _context.PersonalityTypes
                    .FirstOrDefaultAsync(p => p.TypeId == model.TypeId);

                if (personalityType == null)
                {
                    _logger.LogWarning("Personality type not found: {TypeId}", model.TypeId);
                    return false;
                }

                // Check if new TypeCode conflicts with another record
                var codeConflict = await _context.PersonalityTypes
                    .AnyAsync(p => p.TypeCode == model.TypeCode && p.TypeId != model.TypeId);

                if (codeConflict)
                {
                    _logger.LogWarning("Personality type code conflict: {TypeCode}", model.TypeCode);
                    return false;
                }

                personalityType.CategoryId = model.CategoryId;
                personalityType.TypeCode = model.TypeCode.ToUpperInvariant();
                personalityType.TypeName = model.TypeName;
                personalityType.TypeNickname = model.TypeNickname;
                personalityType.Description = model.Description;
                personalityType.Strengths = ConvertTextToJsonArray(model.StrengthsText);
                personalityType.Weaknesses = ConvertTextToJsonArray(model.WeaknessesText);
                personalityType.CareerPaths = ConvertTextToJsonArray(model.CareerPathsText);
                personalityType.FamousPersons = ConvertTextToJsonArray(model.FamousPersonsText);
                personalityType.IconClass = model.IconClass;
                personalityType.ColorCode = model.ColorCode;
                personalityType.ImageUrl = model.ImageUrl;
                personalityType.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated personality type: {TypeId}", model.TypeId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating personality type: {TypeId}", model.TypeId);
                return false;
            }
        }

        public async Task<bool> DeletePersonalityTypeAsync(int id)
        {
            try
            {
                var personalityType = await _context.PersonalityTypes
                    .FirstOrDefaultAsync(p => p.TypeId == id);

                if (personalityType == null)
                {
                    _logger.LogWarning("Personality type not found: {TypeId}", id);
                    return false;
                }

                _context.PersonalityTypes.Remove(personalityType);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted personality type: {TypeId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting personality type: {TypeId}", id);
                return false;
            }
        }

        // Helper method: Convert multiline text to JSON array
        private string? ConvertTextToJsonArray(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line))
                .ToList();

            return lines.Any() ? JsonSerializer.Serialize(lines) : null;
        }
        #endregion

        // Thêm vào cuối class TestManagementService, trước #endregion PersonalityType Management

        #region Test Submission & Results

        public async Task<TestResultViewModel> SubmitTestAsync(SubmitTestRequest request)
        {
            try
            {
                _logger.LogInformation("Submitting test {TestId} for user {UserId}", request.TestId, request.UserId);

                // 1. Validate test
                var test = await _context.Tests
                    .Include(t => t.Category)
                    .FirstOrDefaultAsync(t => t.TestId == request.TestId);

                if (test == null)
                    throw new InvalidOperationException($"Test {request.TestId} not found");

                // ✅ LOG: Category info
                _logger.LogInformation("Test: {TestName}, Category: {CategoryCode} ({CategoryName})",
                    test.TestName, test.Category.CategoryCode, test.Category.CategoryName);

                // 2. Validate user
                var user = await _context.Users.FindAsync(request.UserId);
                if (user == null)
                    throw new InvalidOperationException($"User {request.UserId} not found");

                // 3. Get questions
                var questions = await _context.Questions
                    .Where(q => q.TestId == request.TestId && q.IsActive)
                    .Include(q => q.AnswerOptions)
                    .ToListAsync();

                if (!questions.Any())
                    throw new InvalidOperationException("Test has no active questions");

                // 4. Create session
                var session = new TestSession
                {
                    UserId = request.UserId,
                    TestId = request.TestId,
                    StartedAt = DateTime.UtcNow.AddSeconds(-request.TimeSpent),
                    CompletedAt = DateTime.UtcNow,
                    IsCompleted = true,
                    TotalScore = 0
                };

                _context.TestSessions.Add(session);
                await _context.SaveChangesAsync();

                // 5. Process answers
                var dimensionScores = new Dictionary<string, int>();
                var answerDetails = new List<AnswerDetailDto>();
                int totalScore = 0;

                foreach (var questionAnswer in request.Answers)
                {
                    var questionId = questionAnswer.Key;
                    var optionId = questionAnswer.Value;

                    var question = questions.FirstOrDefault(q => q.QuestionId == questionId);
                    if (question == null) continue;

                    var selectedOption = question.AnswerOptions.FirstOrDefault(o => o.OptionId == optionId);
                    if (selectedOption == null) continue;

                    var userAnswer = new UserAnswer
                    {
                        SessionId = session.SessionId,
                        QuestionId = questionId,
                        SelectedOptionId = optionId,
                        AnswerValue = selectedOption.PointValue,
                        AnsweredAt = DateTime.UtcNow
                    };

                    _context.UserAnswers.Add(userAnswer);

                    int pointValue = selectedOption.PointValue;
                    totalScore += pointValue;

                    // ✅ Track dimension scores
                    if (!string.IsNullOrEmpty(selectedOption.ScoreDimension))
                    {
                        if (!dimensionScores.ContainsKey(selectedOption.ScoreDimension))
                        {
                            dimensionScores[selectedOption.ScoreDimension] = 0;
                        }
                        dimensionScores[selectedOption.ScoreDimension] += pointValue;
                    }
                    else
                    {
                        // ✅ LOG: Missing ScoreDimension
                        _logger.LogWarning("⚠️ Question {QuestionId}, Option {OptionId} has NULL ScoreDimension!",
                            questionId, optionId);
                    }

                    answerDetails.Add(new AnswerDetailDto
                    {
                        QuestionId = questionId,
                        QuestionText = question.QuestionText,
                        SelectedOptionId = optionId,
                        SelectedOptionText = selectedOption.OptionText,
                        PointValue = pointValue,
                        ScoreDimension = selectedOption.ScoreDimension
                    });
                }

                // ✅ LOG: Dimension scores
                if (dimensionScores.Any())
                {
                    _logger.LogInformation("Dimension scores: {Scores}",
                        string.Join(", ", dimensionScores.Select(kv => $"{kv.Key}={kv.Value}")));
                }
                else
                {
                    _logger.LogWarning("⚠️ NO dimension scores! Cannot calculate MBTI type!");
                }

                // 6. Determine result
                string? resultTypeCode = null;
                PersonalityTypeResultDto? personalityType = null;
                string resultSummary = "";

                var categoryCode = test.Category.CategoryCode.ToUpperInvariant();

                // ✅ FIX: Check if dimensionScores has data before calculating MBTI
                if ((categoryCode == "MBTI" || categoryCode == "PERSONALITY") && dimensionScores.Any())
                {
                    resultTypeCode = CalculateMBTIType(dimensionScores);
                    _logger.LogInformation("Calculated MBTI Type: {TypeCode}", resultTypeCode);

                    personalityType = await GetPersonalityTypeDetailsAsync(resultTypeCode);

                    if (personalityType == null)
                    {
                        _logger.LogWarning("⚠️ PersonalityType '{TypeCode}' not found in database!", resultTypeCode);
                        resultSummary = $"Type: {resultTypeCode} (Data not available)";
                    }
                    else
                    {
                        resultSummary = $"Personality Type: {resultTypeCode} - {personalityType.TypeName}";
                    }
                }
                else if (categoryCode == "VARK")
                {
                    if (dimensionScores.Any())
                    {
                        resultTypeCode = GetDominantDimension(dimensionScores);
                        resultSummary = $"Learning Style: {GetVARKStyleName(resultTypeCode)}";
                    }
                    else
                    {
                        resultTypeCode = "N/A";
                        resultSummary = "No learning style data available";
                    }
                }
                else if (categoryCode == "IQ" || categoryCode == "INTELLIGENCE")
                {
                    int iqScore = CalculateIQScore(totalScore, questions.Count);
                    resultTypeCode = GetIQCategory(iqScore);
                    resultSummary = $"IQ Score: {iqScore} ({resultTypeCode})";
                }
                else
                {
                    resultTypeCode = "GENERAL";
                    resultSummary = $"Total Score: {totalScore}/{questions.Count * 10}";
                }

                // 7. Update session
                session.TotalScore = totalScore;
                session.ResultTypeCode = resultTypeCode;
                session.ResultJson = JsonSerializer.Serialize(new
                {
                    dimensionScores,
                    totalScore,
                    resultTypeCode,
                    resultSummary,
                    categoryCode,
                    answeredQuestions = request.Answers.Count,
                    totalQuestions = questions.Count
                });

                await _context.SaveChangesAsync();

                _logger.LogInformation("Test completed: SessionId={SessionId}, Type={Type}, Summary={Summary}",
                    session.SessionId, resultTypeCode, resultSummary);

                // 8. Return result
                return new TestResultViewModel
                {
                    SessionId = session.SessionId,
                    TestId = test.TestId,
                    TestName = test.TestName,
                    UserId = user.UserId,
                    UserName = $"{user.FirstName} {user.LastName}".Trim(),
                    StartedAt = session.StartedAt,
                    CompletedAt = session.CompletedAt ?? DateTime.UtcNow,
                    TimeSpent = request.TimeSpent,
                    TotalQuestions = questions.Count,
                    AnsweredQuestions = request.Answers.Count,
                    TotalScore = totalScore,
                    ResultTypeCode = resultTypeCode,
                    PersonalityType = personalityType,
                    DimensionScores = dimensionScores,
                    Answers = answerDetails,
                    IsCompleted = true,
                    CategoryCode = categoryCode,
                    ResultSummary = resultSummary
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting test");
                throw;
            }
        }

        public async Task<TestSessionViewModel?> GetTestSessionAsync(int sessionId)
        {
            try
            {
                var session = await _context.TestSessions
                    .Include(s => s.Test)
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId);

                if (session == null) return null;

                var timeSpent = session.CompletedAt.HasValue
                    ? (int)(session.CompletedAt.Value - session.StartedAt).TotalSeconds
                    : (int)(DateTime.UtcNow - session.StartedAt).TotalSeconds;

                return new TestSessionViewModel
                {
                    SessionId = session.SessionId,
                    TestId = session.TestId,
                    TestName = session.Test.TestName,
                    StartedAt = session.StartedAt,
                    CompletedAt = session.CompletedAt,
                    IsCompleted = session.IsCompleted,
                    TotalScore = session.TotalScore,
                    ResultTypeCode = session.ResultTypeCode,
                    TimeSpent = timeSpent
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test session {SessionId}", sessionId);
                return null;
            }
        }

        public async Task<List<TestSessionViewModel>> GetUserTestHistoryAsync(int userId, int? testId = null)
        {
            try
            {
                var query = _context.TestSessions
                    .Include(s => s.Test)
                    .Where(s => s.UserId == userId);

                if (testId.HasValue)
                {
                    query = query.Where(s => s.TestId == testId.Value);
                }

                var sessions = await query
                    .OrderByDescending(s => s.StartedAt)
                    .Select(s => new TestSessionViewModel
                    {
                        SessionId = s.SessionId,
                        TestId = s.TestId,
                        TestName = s.Test.TestName,
                        StartedAt = s.StartedAt,
                        CompletedAt = s.CompletedAt,
                        IsCompleted = s.IsCompleted,
                        TotalScore = s.TotalScore,
                        ResultTypeCode = s.ResultTypeCode,
                        TimeSpent = s.CompletedAt.HasValue
                            ? (int)(s.CompletedAt.Value - s.StartedAt).TotalSeconds
                            : (int)(DateTime.UtcNow - s.StartedAt).TotalSeconds
                    })
                    .ToListAsync();

                return sessions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test history for user {UserId}", userId);
                return new List<TestSessionViewModel>();
            }
        }

        #region Helper Methods

        private string GetDominantDimension(Dictionary<string, int> scores)
        {
            if (!scores.Any()) return "N/A";

            var dominant = scores.OrderByDescending(kv => kv.Value).First();
            return dominant.Key;
        }

        private string GetVARKStyleName(string code)
        {
            return code switch
            {
                "V" => "Visual (Học qua hình ảnh)",
                "A" => "Aural (Học qua âm thanh)",
                "R" => "Read/Write (Học qua đọc viết)",
                "K" => "Kinesthetic (Học qua thực hành)",
                _ => "Unknown"
            };
        }

        private int CalculateIQScore(int totalScore, int totalQuestions)
        {
            // Simple IQ calculation: map score to IQ range
            double percentage = (double)totalScore / (totalQuestions * 10) * 100;

            // IQ formula: 100 + (percentage - 50) * 0.6
            int iq = (int)(100 + (percentage - 50) * 0.6);

            return Math.Clamp(iq, 70, 145); // IQ range: 70-145
        }

        private string GetIQCategory(int iqScore)
        {
            return iqScore switch
            {
                >= 130 => "Very Superior",
                >= 120 => "Superior",
                >= 110 => "High Average",
                >= 90 => "Average",
                >= 80 => "Low Average",
                >= 70 => "Borderline",
                _ => "Below Average"
            };
        }

        private async Task<PersonalityTypeResultDto?> GetPersonalityTypeDetailsAsync(string? typeCode)
        {
            if (string.IsNullOrEmpty(typeCode)) return null;

            var personalityTypeEntity = await _context.PersonalityTypes
                .FirstOrDefaultAsync(p => p.TypeCode == typeCode);

            if (personalityTypeEntity == null) return null;

            return new PersonalityTypeResultDto
            {
                TypeId = personalityTypeEntity.TypeId,
                TypeCode = personalityTypeEntity.TypeCode,
                TypeName = personalityTypeEntity.TypeName,
                TypeNickname = personalityTypeEntity.TypeNickname,
                Description = personalityTypeEntity.Description,
                Strengths = ParseJsonArray(personalityTypeEntity.Strengths),
                Weaknesses = ParseJsonArray(personalityTypeEntity.Weaknesses),
                CareerPaths = ParseJsonArray(personalityTypeEntity.CareerPaths),
                FamousPersons = ParseJsonArray(personalityTypeEntity.FamousPersons),
                ColorCode = personalityTypeEntity.ColorCode,
                IconClass = personalityTypeEntity.IconClass
            };
        }

        private string CalculateMBTIType(Dictionary<string, int> dimensionScores)
        {
            var mbtiType = "";

            // E vs I
            var eScore = dimensionScores.GetValueOrDefault("E", 0);
            var iScore = dimensionScores.GetValueOrDefault("I", 0);
            mbtiType += eScore > iScore ? "E" : "I";

            // S vs N
            var sScore = dimensionScores.GetValueOrDefault("S", 0);
            var nScore = dimensionScores.GetValueOrDefault("N", 0);
            mbtiType += sScore > nScore ? "S" : "N";

            // T vs F
            var tScore = dimensionScores.GetValueOrDefault("T", 0);
            var fScore = dimensionScores.GetValueOrDefault("F", 0);
            mbtiType += tScore > fScore ? "T" : "F";

            // J vs P
            var jScore = dimensionScores.GetValueOrDefault("J", 0);
            var pScore = dimensionScores.GetValueOrDefault("P", 0);
            mbtiType += jScore > pScore ? "J" : "P";

            return mbtiType;
        }

        private List<string> ParseJsonArray(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        #region VARK Styles Management

        public async Task<VARKStyleManagementViewModel> GetVARKStylesAsync(
            int page,
            int pageSize,
            string? searchTerm = null)
        {
            try
            {
                var query = _context.Varkstyles.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(v =>
                        v.StyleCode.Contains(searchTerm) ||
                        v.StyleName.Contains(searchTerm));
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var varkStyles = await query
                    .OrderBy(v => v.StyleCode)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(v => new VARKStyleViewModel
                    {
                        StyleId = v.StyleId,
                        StyleCode = v.StyleCode,
                        StyleName = v.StyleName,
                        Description = v.Description,
                        LearningTips = v.LearningTips,
                        Weaknesses = v.Weaknesses,
                        Tools = v.Tools,
                        Advice = v.Advice,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .ToListAsync();

                return new VARKStyleManagementViewModel
                {
                    VARKStyles = varkStyles,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize,
                    SearchTerm = searchTerm
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK styles");
                throw;
            }
        }

        public async Task<VARKStyleViewModel?> GetVARKStyleByIdAsync(int id)
        {
            try
            {
                return await _context.Varkstyles
                    .Where(v => v.StyleId == id)
                    .Select(v => new VARKStyleViewModel
                    {
                        StyleId = v.StyleId,
                        StyleCode = v.StyleCode,
                        StyleName = v.StyleName,
                        Description = v.Description,
                        LearningTips = v.LearningTips,
                        Weaknesses = v.Weaknesses,
                        Tools = v.Tools,
                        Advice = v.Advice,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK style by id: {Id}", id);
                return null;
            }
        }

        public async Task<bool> CreateVARKStyleAsync(CreateVARKStyleViewModel model)
        {
            try
            {
                var exists = await _context.Varkstyles
                    .AnyAsync(v => v.StyleCode == model.StyleCode);

                if (exists)
                {
                    _logger.LogWarning("VARK style with code {StyleCode} already exists", model.StyleCode);
                    return false;
                }

                var varkStyle = new Varkstyle
                {
                    StyleCode = model.StyleCode.ToUpperInvariant(),
                    StyleName = model.StyleName,
                    Description = model.Description,
                    LearningTips = ConvertTextToJsonArray(model.LearningTipsText),
                    Weaknesses = ConvertTextToJsonArray(model.WeaknessesText),
                    Tools = ConvertTextToJsonArray(model.ToolsText),
                    Advice = ConvertTextToJsonArray(model.AdviceText),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Varkstyles.Add(varkStyle);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created VARK style: {StyleCode}", model.StyleCode);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating VARK style");
                return false;
            }
        }

        public async Task<bool> UpdateVARKStyleAsync(UpdateVARKStyleViewModel model)
        {
            try
            {
                var varkStyle = await _context.Varkstyles
                    .FirstOrDefaultAsync(v => v.StyleId == model.StyleId);

                if (varkStyle == null)
                {
                    _logger.LogWarning("VARK style not found: {StyleId}", model.StyleId);
                    return false;
                }

                var codeConflict = await _context.Varkstyles
                    .AnyAsync(v => v.StyleCode == model.StyleCode && v.StyleId != model.StyleId);

                if (codeConflict)
                {
                    _logger.LogWarning("VARK style code conflict: {StyleCode}", model.StyleCode);
                    return false;
                }

                varkStyle.StyleCode = model.StyleCode.ToUpperInvariant();
                varkStyle.StyleName = model.StyleName;
                varkStyle.Description = model.Description;
                varkStyle.LearningTips = ConvertTextToJsonArray(model.LearningTipsText);
                varkStyle.Weaknesses = ConvertTextToJsonArray(model.WeaknessesText);
                varkStyle.Tools = ConvertTextToJsonArray(model.ToolsText);
                varkStyle.Advice = ConvertTextToJsonArray(model.AdviceText);
                varkStyle.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated VARK style: {StyleId}", model.StyleId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating VARK style: {StyleId}", model.StyleId);
                return false;
            }
        }

        public async Task<bool> DeleteVARKStyleAsync(int id)
        {
            try
            {
                var varkStyle = await _context.Varkstyles
                    .FirstOrDefaultAsync(v => v.StyleId == id);

                if (varkStyle == null)
                {
                    _logger.LogWarning("VARK style not found: {StyleId}", id);
                    return false;
                }

                _context.Varkstyles.Remove(varkStyle);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted VARK style: {StyleId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting VARK style: {StyleId}", id);
                return false;
            }
        }

        public async Task<VARKStyleViewModel?> GetVARKStyleByCodeAsync(string styleCode)
        {
            try
            {
                return await _context.Varkstyles
                    .Where(v => v.StyleCode == styleCode.ToUpperInvariant())
                    .Select(v => new VARKStyleViewModel
                    {
                        StyleId = v.StyleId,
                        StyleCode = v.StyleCode,
                        StyleName = v.StyleName,
                        Description = v.Description,
                        LearningTips = v.LearningTips,
                        Weaknesses = v.Weaknesses,
                        Tools = v.Tools,
                        Advice = v.Advice,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK style by code: {StyleCode}", styleCode);
                return null;
            }
        }

        public async Task<List<VARKStyleViewModel>> GetAllVARKStylesAsync()
        {
            var varkStyles = await _context.Varkstyles
                .OrderBy(v => v.StyleCode)
                .Select(v => new VARKStyleViewModel
                {
                    StyleId = v.StyleId,
                    StyleCode = v.StyleCode,
                    StyleName = v.StyleName,
                    Description = v.Description,
                    LearningTips = v.LearningTips,
                    Weaknesses = v.Weaknesses,
                    Tools = v.Tools,
                    Advice = v.Advice,
                    CreatedAt = v.CreatedAt,
                    UpdatedAt = v.UpdatedAt
                })
                .ToListAsync();

            return varkStyles;
        }

        #endregion
        #endregion
        #endregion
    }
}
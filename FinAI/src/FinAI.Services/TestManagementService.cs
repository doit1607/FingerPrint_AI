using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinAI.Services
{
    public class TestManagementService : ITestManagementService
    {

        private readonly FinAIDbContext _context;

        private readonly ILogger<TestManagementService> _logger;

        public TestManagementService(FinAIDbContext context, ILogger<TestManagementService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<bool> CreateTestAsync(CreateTestViewModel model)
        {
            try
            {
                var category = await _context.TestCategories
                    .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId);

                if (category == null)
                {
                    _logger.LogWarning("Category not found: {Category}", model.CategoryId);
                    return false;
                }

                var test = new Test
                {
                    CategoryId = category.CategoryId,
                    TestName = model.TestName,
                    TestSlug = GenerateSlug(model.TestName),
                    Description = model.Description,
                    Instructions = model.Instructions,
                    DurationMinutes = model.DurationMinutes,
                    TotalQuestions = 0,
                    PassingScore = null,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Tests.Add(test);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new test: {Title} with ID: {TestId}", model.TestName, test.TestId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating test");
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
                    TestName = test.TestName,
                    Description = test.Description ?? "",
                    CategoryName = test.Category.CategoryName,
                    CategoryId = test.CategoryId,
                    IsActive = test.IsActive,
                    TotalQuestions = test.TotalQuestions,
                    DurationMinutes = test.DurationMinutes ?? 0,
                    Instructions = test.Instructions,
                    TotalAttempts = totalSessions,
                    CompletionRate = completionRate,
                    CreatedAt = test.CreatedAt,
                    UpdatedAt = test.UpdatedAt,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test by id: {Id}", id);
                return null;
            }
        }

        public async Task<List<TestCategoryViewModel>> GetTestCategoriesAsync()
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

        public async Task<TestManagementViewModel> GetTestsAsync(int page, int pageSize, string searchTerm, string categoryFilter)
        {
            try
            {
                var query = _context.Tests
                    .Include(t => t.Category)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    var lowered = searchTerm.ToLower();
                    query = query.Where(t =>
                        t.TestName.ToLower().Contains(lowered) ||
                        (t.Description != null && t.Description.ToLower().Contains(lowered)));
                }

                if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
                {
                    query = query.Where(t => t.Category.CategoryName == categoryFilter);
                }

                var totalTests = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalTests / (double)pageSize);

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
                        TestName = t.TestName,
                        Description = t.Description,
                        CategoryName = t.CategoryName,
                        IsActive = t.IsActive,
                        TotalQuestions = t.TotalQuestions,
                        DurationMinutes = t.DurationMinutes,
                        TotalAttempts = totalSessions,
                        CompletionRate = completionRate,
                        CreatedAt = t.CreatedAt,
                        UpdatedAt = t.UpdatedAt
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
                    CategoryFilter = categoryFilter
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tests from database");
                throw;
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

        public async Task<bool> UpdateTestAsync(UpdateTestViewModel model)
        {
            try
            {
                var test = await _context.Tests.FindAsync(model.Id);
                if (test == null) return false;


                test.TestName = model.TestName;
                test.Description = model.Description;
                test.Instructions = model.Instructions;
                test.DurationMinutes = model.DurationMinutes;
                test.IsActive = model.IsActive;
                test.UpdatedAt = DateTime.UtcNow;

                // Cập nhật Category nếu thay đổi
                if (model.CategoryId > 0)
                {
                    var category = await _context.TestCategories
                        .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId);

                    if (category != null)
                    {
                        test.CategoryId = model.CategoryId;
                    }
                }

                test.TotalQuestions = await _context.Questions
                    .Where(q => q.TestId == model.Id && q.IsActive)
                    .CountAsync();

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated test: {Id} - {Title}", model.Id, model.TestName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating test: {Id}", model.Id);
                return false;
            }
        }
        public string GenerateSlug(string title)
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

    }
}

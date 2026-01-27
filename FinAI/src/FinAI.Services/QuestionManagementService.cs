using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace FinAI.Services
{
    public class QuestionManagementService : IQuestionManagementService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<QuestionManagementService> _logger;

        public QuestionManagementService(FinAIDbContext context, ILogger<QuestionManagementService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<Guid> CreateQuestionAsync(CreateQuestionViewModel model)
        {
            try
            {
                // 1️⃣ Kiểm tra test tồn tại
                var test = await _context.Tests.FindAsync(model.TestId);
                if (test == null)
                {
                    _logger.LogWarning("Test not found: {TestId}", model.TestId);
                    return Guid.Empty;
                }

                // 2️⃣ Tính display order tự động nếu chưa truyền
                var maxOrder = await _context.Questions
                    .Where(q => q.TestId == model.TestId)
                    .MaxAsync(q => (int?)q.DisplayOrder) ?? 0;

                var question = new Question
                {
                    TestId = model.TestId,
                    QuestionText = model.QuestionText.Trim(),
                    QuestionType = model.QuestionType,
                    QuestionCategory = model.QuestionCategory,
                    DisplayOrder = model.DisplayOrder > 0 ? model.DisplayOrder : maxOrder + 1,
                    IsRequired = model.IsRequired,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Questions.Add(question);
                await _context.SaveChangesAsync(); // cần để có QuestionId

                // 3️⃣ Thêm AnswerOptions (mapping từ ViewModel → Entity)
                if (model.AnswerOptions != null && model.AnswerOptions.Any())
                {
                    var answerOptions = model.AnswerOptions
                        .Where(o => !string.IsNullOrWhiteSpace(o.OptionText))
                        .Select((opt, index) => new AnswerOption
                        {
                            QuestionId = question.QuestionId,
                            OptionText = opt.OptionText.Trim(),
                            OptionValue = opt.OptionValue,
                            PointValue = opt.PointValue,
                            ScoreDimension = opt.ScoreDimension,
                            DisplayOrder = opt.DisplayOrder > 0 ? opt.DisplayOrder : index + 1,
                            CreatedAt = DateTime.UtcNow
                        })
                        .ToList();

                    _context.AnswerOptions.AddRange(answerOptions);
                    await _context.SaveChangesAsync();
                }

                test.TotalQuestions = await _context.Questions
                    .CountAsync(q => q.TestId == model.TestId && q.IsActive);

                test.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Created question {QuestionId} for test {TestId}",
                    question.QuestionId,
                    model.TestId
                );

                return question.QuestionId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating question");
                return Guid.Empty;
            }
        }

        public async Task<bool> DeleteQuestionAsync(Guid questionId)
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

        public async Task<QuestionDetailViewModel?> GetQuestionByIdAsync(Guid questionId)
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

        public async Task<List<QuestionDetailViewModel>> GetQuestionsByTestIdAsync(Guid testId)
        {
            try
            {
                var questions = await _context.Questions
                    .Where(q => q.TestId == testId && q.IsActive)
                    .Include(q => q.AnswerOptions.Where(a => a.DisplayOrder > 0).OrderBy(a => a.DisplayOrder))
                    .OrderBy(q => q.DisplayOrder)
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

        public async Task<bool> ToggleQuestionStatusAsync(Guid questionId)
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
                            DisplayOrder = optModel.DisplayOrder,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.AnswerOptions.Add(newOption);
                    }
                }

                await _context.SaveChangesAsync();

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
    }
}

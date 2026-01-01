using FinAI.ViewModels;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class MBTIQuestionService : IMBTIQuestionService
    {
        private readonly FinAIDbContext _context;

        public MBTIQuestionService(FinAIDbContext context)
        {
            _context = context;
        }

        public async Task<MBTIQuestionManagementViewModel> GetQuestionsAsync(int page, int pageSize, string searchTerm, string dimensionFilter)
        {
            var query = _context.Mbtiquestions
                .Include(q => q.MbtianswerOptions)
                .AsQueryable();

            // Filter by search term
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(q => q.QuestionText.Contains(searchTerm));
            }

            // Filter by dimension
            if (dimensionFilter != "All")
            {
                query = query.Where(q => q.QuestionCategory == dimensionFilter);
            }

            var totalQuestions = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalQuestions / (double)pageSize);

            var questions = await query
                .OrderBy(q => q.DisplayOrder)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Count questions by dimension
            var dimensionCounts = await _context.Mbtiquestions
                .GroupBy(q => q.QuestionCategory)
                .Select(g => new { Dimension = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Dimension, x => x.Count);

            return new MBTIQuestionManagementViewModel
            {
                Questions = questions.Select(q => MapToQuestionDto(q)).ToList(),
                TotalQuestions = totalQuestions,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                DimensionFilter = dimensionFilter,
                DimensionCounts = dimensionCounts
            };
        }

        public async Task<MBTIQuestionDto?> GetQuestionByIdAsync(int id)
        {
            var question = await _context.Mbtiquestions
                .Include(q => q.MbtianswerOptions)
                .FirstOrDefaultAsync(q => q.QuestionId == id);

            if (question == null)
                return null;

            return MapToQuestionDto(question);
        }

        public async Task<bool> CreateQuestionAsync(CreateMBTIQuestionViewModel model)
        {
            try
            {
                Console.WriteLine($"[DEBUG] CreateQuestionAsync started");
                Console.WriteLine($"[DEBUG] Text: {model.Text}");
                Console.WriteLine($"[DEBUG] Dimension: {model.Dimension}");
                Console.WriteLine($"[DEBUG] Answers count: {model.Answers?.Count ?? 0}");
                Console.WriteLine($"[DEBUG] OrderIndex: {model.OrderIndex}");
                Console.WriteLine($"[DEBUG] IsActive: {model.IsActive}");

                // Validate input
                if (string.IsNullOrWhiteSpace(model.Text))
                {
                    Console.WriteLine("[ERROR] Question text is empty");
                    throw new ArgumentException("Question text cannot be empty");
                }

                // ✅ SỬA: Validate dimension với format đúng (E/I, S/N, T/F, J/P)
                var validDimensions = new[] { "E/I", "I/E", "S/N", "N/S", "T/F", "F/T", "J/P", "P/J" };
                if (string.IsNullOrWhiteSpace(model.Dimension) || !validDimensions.Contains(model.Dimension))
                {
                    Console.WriteLine($"[ERROR] Invalid dimension: {model.Dimension}");
                    throw new ArgumentException($"Dimension must be one of: {string.Join(", ", validDimensions)}");
                }

                if (model.Answers == null || model.Answers.Count < 2)
                {
                    Console.WriteLine($"[ERROR] Not enough answers: {model.Answers?.Count ?? 0}");
                    throw new ArgumentException("Must have at least 2 answers");
                }

                if (model.Answers.Count > 10)
                {
                    Console.WriteLine($"[ERROR] Too many answers: {model.Answers.Count}");
                    throw new ArgumentException("Cannot have more than 10 answers");
                }

                // Check for empty answers
                var emptyAnswers = model.Answers.Where(a => string.IsNullOrWhiteSpace(a)).ToList();
                if (emptyAnswers.Any())
                {
                    Console.WriteLine($"[ERROR] Found {emptyAnswers.Count} empty answers");
                    throw new ArgumentException("All answers must have content");
                }

                Console.WriteLine("[DEBUG] Validation passed, creating question...");

                // Tạo câu hỏi mới
                var displayOrder = model.OrderIndex > 0 ? model.OrderIndex : await GetNextDisplayOrderAsync();
                Console.WriteLine($"[DEBUG] Display order: {displayOrder}");

                var question = new Mbtiquestion
                {
                    QuestionText = model.Text,
                    QuestionCategory = model.Dimension, // ✅ Giờ đã đúng format: E/I, S/N, T/F, J/P
                    QuestionType = "SingleChoice",
                    DisplayOrder = displayOrder,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Mbtiquestions.Add(question);
                Console.WriteLine("[DEBUG] Question added to context, saving...");
                
                await _context.SaveChangesAsync();
                Console.WriteLine($"[DEBUG] Question saved with ID: {question.QuestionId}");

                // Tạo các options cho câu hỏi
                if (model.Answers != null && model.Answers.Any())
                {
                    Console.WriteLine($"[DEBUG] Creating {model.Answers.Count} answer options...");
                    var options = CreateAnswerOptions(question.QuestionId, model.Answers, model.Dimension);
                    Console.WriteLine($"[DEBUG] Created {options.Count} answer options");
                    
                    _context.MbtianswerOptions.AddRange(options);
                    await _context.SaveChangesAsync();
                    Console.WriteLine("[DEBUG] Answer options saved");
                }

                Console.WriteLine("[DEBUG] CreateQuestionAsync completed successfully");
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"[ERROR] Database update failed: {dbEx.Message}");
                Console.WriteLine($"[ERROR] Inner exception: {dbEx.InnerException?.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {dbEx.StackTrace}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error creating MBTI question: {ex.Message}");
                Console.WriteLine($"[ERROR] Exception type: {ex.GetType().Name}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        public async Task<bool> UpdateQuestionAsync(EditMBTIQuestionViewModel model)
        {
            try
            {
                Console.WriteLine($"[DEBUG] UpdateQuestionAsync started for ID: {model.Id}");
                
                var question = await _context.Mbtiquestions
                    .Include(q => q.MbtianswerOptions)
                    .ThenInclude(o => o.MbtiuserAnswers) 
                    .FirstOrDefaultAsync(q => q.QuestionId == model.Id);

                if (question == null)
                {
                    Console.WriteLine($"[ERROR] Question with ID {model.Id} not found");
                    return false;
                }

                Console.WriteLine($"[DEBUG] Found question, current options count: {question.MbtianswerOptions.Count}");

                // Update question
                question.QuestionText = model.Text;
                question.QuestionCategory = model.Dimension;
                question.DisplayOrder = model.OrderIndex;
                question.IsActive = model.IsActive;
                question.UpdatedAt = DateTime.Now;

                // ✅ GIẢI PHÁP HOÀN CHỈNH: Xử lý options một cách chính xác
                if (model.Answers != null && model.Answers.Any())
                {
                    Console.WriteLine($"[DEBUG] Processing {model.Answers.Count} new answers");
                    
                    // Lấy tất cả options hiện có
                    var existingOptions = question.MbtianswerOptions.ToList();
                    var newAnswersList = model.Answers;

                    Console.WriteLine($"[DEBUG] Existing options: {existingOptions.Count}, New answers: {newAnswersList.Count}");

                    // Tính toán values cho options mới
                    var dimensionParts = model.Dimension.Split('/');
                    string trait1 = dimensionParts[0].Trim();
                    string trait2 = dimensionParts[1].Trim();
                    int maxScore = 3;
                    int scoreStep = newAnswersList.Count > 1 ? maxScore / (newAnswersList.Count - 1) : 0;

                    // ✅ BƯỚC 1: XÓA các options CHƯA được sử dụng
                    var unusedOptions = existingOptions.Where(o => !o.MbtiuserAnswers.Any()).ToList();
                    if (unusedOptions.Any())
                    {
                        Console.WriteLine($"[DEBUG] Removing {unusedOptions.Count} unused options");
                        _context.MbtianswerOptions.RemoveRange(unusedOptions);
                    }

                    // ✅ BƯỚC 2: ĐÁNH DẤU options ĐÃ được sử dụng bằng cách set DisplayOrder âm
                    var usedOptions = existingOptions.Where(o => o.MbtiuserAnswers.Any()).ToList();
                    if (usedOptions.Any())
                    {
                        Console.WriteLine($"[DEBUG] Marking {usedOptions.Count} used options as archived (DisplayOrder < 0)");
                        foreach (var usedOption in usedOptions)
                        {
                            // Set DisplayOrder âm để đánh dấu là options cũ (archived)
                            // Nhưng vẫn giữ lại để tính điểm cho các bài test cũ
                            usedOption.DisplayOrder = -Math.Abs(usedOption.DisplayOrder);
                        }
                    }

                    // ✅ BƯỚC 3: TẠO MỚI TẤT CẢ options từ danh sách answers mới
                    Console.WriteLine($"[DEBUG] Creating {newAnswersList.Count} new active options");
                    for (int i = 0; i < newAnswersList.Count; i++)
                    {
                        int scoreValue = maxScore - (i * scoreStep);
                        if (scoreValue < 0) scoreValue = 0;
                        string optionValue = i < (newAnswersList.Count / 2.0) ? trait1 : trait2;

                        var newOption = new MbtianswerOption
                        {
                            QuestionId = question.QuestionId,
                            OptionText = newAnswersList[i].Trim(),
                            OptionValue = optionValue,
                            ScoreValue = scoreValue,
                            DisplayOrder = i + 1, // ✅ DisplayOrder dương = options hiện tại đang dùng
                            CreatedAt = DateTime.Now
                        };
                        
                        _context.MbtianswerOptions.Add(newOption);
                        Console.WriteLine($"[DEBUG] Created option {i+1}: '{newOption.OptionText}' (Value: {optionValue}, Score: {scoreValue})");
                    }

                    Console.WriteLine($"[INFO] Options with DisplayOrder > 0: Current active options");
                    Console.WriteLine($"[INFO] Options with DisplayOrder < 0: Archived options (for historical test data)");
                }

                Console.WriteLine("[DEBUG] Saving changes to database...");
                await _context.SaveChangesAsync();
                Console.WriteLine("[DEBUG] UpdateQuestionAsync completed successfully");
                
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"[ERROR] Database update failed: {dbEx.Message}");
                Console.WriteLine($"[ERROR] Inner exception: {dbEx.InnerException?.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {dbEx.StackTrace}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error updating MBTI question: {ex.Message}");
                Console.WriteLine($"[ERROR] Exception type: {ex.GetType().Name}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        public async Task<bool> DeleteQuestionAsync(int id)
        {
            try
            {
                var question = await _context.Mbtiquestions
                    .Include(q => q.MbtianswerOptions)
                    .Include(q => q.MbtiuserAnswers)
                    .FirstOrDefaultAsync(q => q.QuestionId == id);

                if (question == null)
                    return false;

                // Check if question has been used in any test session
                if (question.MbtiuserAnswers.Any())
                {
                    // Soft delete - just mark as inactive
                    question.IsActive = false;
                    question.UpdatedAt = DateTime.Now;
                }
                else
                {
                    // Hard delete - remove completely
                    _context.MbtianswerOptions.RemoveRange(question.MbtianswerOptions);
                    _context.Mbtiquestions.Remove(question);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleQuestionStatusAsync(int id)
        {
            try
            {
                var question = await _context.Mbtiquestions
                    .FirstOrDefaultAsync(q => q.QuestionId == id);

                if (question == null)
                    return false;

                question.IsActive = !question.IsActive;
                question.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ReorderQuestionsAsync(List<int> questionIds)
        {
            try
            {
                for (int i = 0; i < questionIds.Count; i++)
                {
                    var question = await _context.Mbtiquestions
                        .FirstOrDefaultAsync(q => q.QuestionId == questionIds[i]);

                    if (question != null)
                    {
                        question.DisplayOrder = i + 1;
                        question.UpdatedAt = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<MBTIQuestionDto>> GetAllActiveQuestionsAsync()
        {
            var questions = await _context.Mbtiquestions
                .Where(q => q.IsActive)
                .Include(q => q.MbtianswerOptions.Where(o => o.DisplayOrder > 0)) // ✅ Chỉ lấy options đang active
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();

            return questions.Select(q => MapToQuestionDto(q)).ToList();
        }

        // ✅ Helper: Map từ Entity sang DTO - CHỈ LẤY OPTIONS ĐANG ACTIVE
        private MBTIQuestionDto MapToQuestionDto(Mbtiquestion question)
        {
            // ✅ Chỉ lấy options có DisplayOrder > 0 (active options)
            // Options có DisplayOrder < 0 là archived options (đã được sử dụng trong test cũ)
            var activeOptions = question.MbtianswerOptions
                .Where(o => o.DisplayOrder > 0)
                .OrderBy(o => o.DisplayOrder)
                .ToList();

            return new MBTIQuestionDto
            {
                Id = question.QuestionId,
                Text = question.QuestionText,
                Dimension = question.QuestionCategory,
                Answers = activeOptions
                    .Select(o => o.OptionText)
                    .ToList(),
                AnswerOptions = activeOptions
                    .Select(o => new MBTIAnswerOptionDto
                    {
                        OptionId = o.OptionId,
                        OptionText = o.OptionText,
                        OptionValue = o.OptionValue,
                        ScoreValue = o.ScoreValue,
                        DisplayOrder = o.DisplayOrder
                    })
                    .ToList(),
                OrderIndex = question.DisplayOrder,
                CreatedAt = question.CreatedAt,
                UpdatedAt = question.UpdatedAt,
                IsActive = question.IsActive
            };
        }

        // Helper: Get next display order
        private async Task<int> GetNextDisplayOrderAsync()
        {
            var maxOrder = await _context.Mbtiquestions
                .MaxAsync(q => (int?)q.DisplayOrder) ?? 0;
            return maxOrder + 1;
        }

        private List<MbtianswerOption> CreateAnswerOptions(int questionId, List<string> answers, string dimension)
        {
            Console.WriteLine($"[DEBUG] CreateAnswerOptions - dimension: {dimension}, answers count: {answers.Count}");
            
            var options = new List<MbtianswerOption>();
            
            // ✅ SỬA: Validate dimension với format có dấu "/" (E/I, S/N, T/F, J/P)
            var validDimensions = new[] { "E/I", "I/E", "S/N", "N/S", "T/F", "F/T", "J/P", "P/J" };
            if (string.IsNullOrWhiteSpace(dimension) || !validDimensions.Contains(dimension))
            {
                throw new ArgumentException($"Dimension must be one of: {string.Join(", ", validDimensions)}");
            }

            // Validate answers count
            if (answers == null || answers.Count < 2)
            {
                throw new ArgumentException("Must have at least 2 answers");
            }

            if (answers.Count > 10)
            {
                throw new ArgumentException("Cannot have more than 10 answers");
            }

            // ✅ Parse dimension để lấy 2 traits (bỏ dấu "/")
            var dimensionParts = dimension.Split('/');
            string trait1 = dimensionParts[0].Trim(); // E, I, S, N, T, F, J, P
            string trait2 = dimensionParts[1].Trim(); // I, E, N, S, F, T, P, J

            Console.WriteLine($"[DEBUG] Traits: {trait1} vs {trait2}");

            // Standard MBTI answer pattern: Rất đồng ý (3) -> Rất không đồng ý (0)
            // For 4 answers: [3, 2, 1, 0]
            // For 3 answers: [3, 2, 0]
            // For 2 answers: [3, 0]
            int maxScore = 3;
            int scoreStep = answers.Count > 1 ? maxScore / (answers.Count - 1) : 0;

            Console.WriteLine($"[DEBUG] Max score: {maxScore}, Score step: {scoreStep}");

            for (int i = 0; i < answers.Count; i++)
            {
                // Calculate score: 3 for first answer, 0 for last answer, distributed in between
                int scoreValue = maxScore - (i * scoreStep);
                if (scoreValue < 0) scoreValue = 0;

                // Assign trait: first half gets trait1, second half gets trait2
                string optionValue = i < (answers.Count / 2.0) ? trait1 : trait2;

                Console.WriteLine($"[DEBUG] Answer {i+1}: '{answers[i]}' -> Trait: {optionValue}, Score: {scoreValue}");

                options.Add(new MbtianswerOption
                {
                    QuestionId = questionId,
                    OptionText = answers[i].Trim(),
                    OptionValue = optionValue,
                    ScoreValue = scoreValue,
                    DisplayOrder = i + 1,
                    CreatedAt = DateTime.Now
                });
            }

            Console.WriteLine($"[DEBUG] Created {options.Count} answer options successfully");
            return options;
        }
    }
}
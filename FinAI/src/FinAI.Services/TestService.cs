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
        public async Task<TestResultViewModel> SubmitTestAsync(SubmitTestRequest request)
        {
            try
            {
                _logger.LogInformation("Submitting test {TestId} for user {UserId}", request.TestId, request.UserId);

                var test = await _context.Tests
                    .Include(t => t.Category)
                    .FirstOrDefaultAsync(t => t.TestId == request.TestId);

                if (test == null)
                    throw new InvalidOperationException($"Test {request.TestId} not found");

                _logger.LogInformation("Test: {TestName}, Category: {CategoryCode} ({CategoryName})",
                    test.TestName, test.Category.CategoryCode, test.Category.CategoryName);

                var user = await _context.Users.FindAsync(request.UserId);
                if (user == null)
                    throw new InvalidOperationException($"User {request.UserId} not found");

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
                        _logger.LogWarning("Question {QuestionId}, Option {OptionId} has NULL ScoreDimension!",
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

                if (dimensionScores.Any())
                {
                    _logger.LogInformation("Dimension scores: {Scores}",
                        string.Join(", ", dimensionScores.Select(kv => $"{kv.Key}={kv.Value}")));
                }
                else
                {
                    _logger.LogWarning("NO dimension scores! Cannot calculate MBTI type!");
                }

                string? resultTypeCode = null;
                PersonalityTypeResultDto? personalityType = null;
                string resultSummary = "";
                List<DimensionDetailDto>? detailedResults = null;
                var categoryCode = test.Category.CategoryCode.ToUpperInvariant();

                if ((categoryCode == "MBTI" || categoryCode == "PERSONALITY") && dimensionScores.Any())
                {
                    resultTypeCode = CalculateMBTIType(dimensionScores);
                    _logger.LogInformation("Calculated MBTI Type: {TypeCode}", resultTypeCode);

                    personalityType = await GetPersonalityTypeDetailsAsync(resultTypeCode);

                    if (personalityType == null)
                    {
                        _logger.LogWarning("PersonalityType '{TypeCode}' not found in database!", resultTypeCode);
                        resultSummary = $"Type: {resultTypeCode} (Data not available)";
                    }
                    else
                    {
                        resultSummary = $"Personality Type: {resultTypeCode} - {personalityType.TypeName}";
                    }
                }
                else if ((categoryCode == "HOLLAND" || categoryCode == "CAREER") && dimensionScores.Any())
                {
                    // Tính mã Holland (lấy 3 chiều có điểm cao nhất)
                    resultTypeCode = CalculateHollandCode(dimensionScores);
                    _logger.LogInformation("Calculated Holland Code: {TypeCode}", resultTypeCode);

                    // Tạo detailed results cho 6 chiều RIASEC
                    detailedResults = new List<DimensionDetailDto>();

                    // Danh sách 6 chiều Holland với tên tiếng Việt
                    var hollandDimensions = new Dictionary<string, string>
                    {
                        { "R", "Realistic - Thực tế" },
                        { "I", "Investigative - Nghiên cứu" },
                        { "A", "Artistic - Nghệ thuật" },
                        { "S", "Social - Xã hội" },
                        { "E", "Enterprising - Doanh nghiệp" },
                        { "C", "Conventional - Truyền thống" }
                    };

                    int totalPoints = dimensionScores.Sum(x => x.Value);
                    if (totalPoints == 0) totalPoints = 1;

                    foreach (var dimension in hollandDimensions)
                    {
                        string code = dimension.Key;
                        string name = dimension.Value;
                        int score = dimensionScores.GetValueOrDefault(code, 0);
                        double percent = Math.Round((double)score / totalPoints * 100, 1);

                        var typeInfo = await _context.PersonalityTypes
                            .FirstOrDefaultAsync(p => p.TypeCode == code && p.Category.CategoryCode == "HOLLAND");

                        detailedResults.Add(new DimensionDetailDto
                        {
                            TypeCode = code,
                            TypeName = name,
                            Description = typeInfo?.Description ?? GetHollandDescription(code),
                            Score = score,
                            Percentage = percent,
                            Strengths = typeInfo != null ? ParseJsonArray(typeInfo.Strengths) : GetHollandStrengths(code),
                            Weaknesses = typeInfo != null ? ParseJsonArray(typeInfo.Weaknesses) : new List<string>(),
                            Methods = typeInfo != null ? ParseJsonArray(typeInfo.Advice) : new List<string>(),
                            Tools = typeInfo != null ? ParseJsonArray(typeInfo.LearningTips) : GetHollandCareerPaths(code)
                        });
                    }

                    detailedResults = detailedResults.OrderByDescending(x => x.Score).ToList();
                    var top3 = detailedResults.Take(3).ToList();
                    var top3Codes = string.Join("", top3.Select(x => x.TypeCode));
                    var top3Names = string.Join(", ", top3.Select(x => x.TypeName.Split('-')[0].Trim()));

                    resultSummary = $"Mã Holland: {resultTypeCode} ({top3Names})";

                    // Tạo PersonalityType từ chiều cao nhất
                    if (detailedResults.Any())
                    {
                        var dominant = detailedResults.First();
                        personalityType = new PersonalityTypeResultDto
                        {
                            TypeCode = resultTypeCode,
                            TypeName = $"Mã Holland: {resultTypeCode}",
                            Description = $"Bạn có xu hướng mạnh nhất ở nhóm {dominant.TypeName} ({dominant.Percentage}%)",
                            Strengths = dominant.Strengths,
                            Weaknesses = dominant.Weaknesses,
                            CareerPaths = dominant.Tools,
                            DevelopmentAdvice = dominant.Methods
                        };
                    }
                }
                else if (categoryCode == "VARK")
                {
                    detailedResults = new List<DimensionDetailDto>();

                    if (dimensionScores.Any())
                    {
                        var varkTypes = await _context.PersonalityTypes
                            .Where(p => p.Category.CategoryCode == "VARK")
                            .ToListAsync();

                        int totalPoints = dimensionScores.Sum(x => x.Value);
                        if (totalPoints == 0) totalPoints = 1;

                        foreach (var type in varkTypes)
                        {
                            int score = dimensionScores.GetValueOrDefault(type.TypeCode, 0);
                            double percent = Math.Round((double)score / totalPoints * 100, 1);

                            detailedResults.Add(new DimensionDetailDto
                            {
                                TypeCode = type.TypeCode,
                                TypeName = type.TypeName,
                                Description = type.Description,
                                Score = score,
                                Percentage = percent,
                                Strengths = ParseJsonArray(type.Strengths),
                                Weaknesses = ParseJsonArray(type.Weaknesses),
                                Methods = ParseJsonArray(type.Advice),
                                Tools = ParseJsonArray(type.LearningTips)
                            });
                        }

                        detailedResults = detailedResults.OrderByDescending(x => x.Score).ToList();

                        if (detailedResults.Any())
                        {
                            var winner = detailedResults.First();
                            resultTypeCode = winner.TypeCode;
                            resultSummary = $"Phong cách chủ đạo: {winner.TypeName} ({winner.Percentage}%)";

                            personalityType = new PersonalityTypeResultDto
                            {
                                TypeCode = winner.TypeCode,
                                TypeName = winner.TypeName,
                                Description = winner.Description,
                                Strengths = winner.Strengths,
                                Weaknesses = winner.Weaknesses,

                                LearningTip = winner.Tools,        
                                DevelopmentAdvice = winner.Methods
                            };
                        }
                    }
                    else
                    {
                        resultTypeCode = "N/A";
                        resultSummary = "Chưa đủ dữ liệu.";
                    }
                }
                else
                {
                    resultTypeCode = "GENERAL";
                    resultSummary = $"Total Score: {totalScore}/{questions.Count * 10}";
                }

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

                bool isPremium = await IsUserPremiumAsync(user.UserId);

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
                    CategoryCode = categoryCode,
                    DetailedResults = (categoryCode == "VARK" || categoryCode == "HOLLAND" || categoryCode == "CAREER") 
                        ? detailedResults 
                        : null,
                    IsCompleted = true,
                    ResultSummary = isPremium
             ? resultSummary
             : "Bạn đã hoàn thành bài test. Vui lòng nâng cấp Premium để xem phân tích chi tiết.",

                    PersonalityType = personalityType,
                    DimensionScores = dimensionScores,
                    Answers = isPremium ? answerDetails : null,
                    IsLocked = !isPremium
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting test");
                throw;
            }
        }

        public async Task<TestSessionViewModel?> GetTestSessionAsync(Guid sessionId)
        {
            try
            {
                var session = await _context.TestSessions
                    .Include(s => s.Test)
                        .ThenInclude(t => t.Category)
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId);

                if (session == null) return null;

                var timeSpent = session.CompletedAt.HasValue
                    ? (int)(session.CompletedAt.Value - session.StartedAt).TotalSeconds
                    : (int)(DateTime.UtcNow - session.StartedAt).TotalSeconds;

                var dimensionScores = new Dictionary<string, int>();
                if (!string.IsNullOrEmpty(session.ResultJson))
                {
                    try
                    {
                        using (JsonDocument doc = JsonDocument.Parse(session.ResultJson))
                        {
                            if (doc.RootElement.TryGetProperty("dimensionScores", out JsonElement scoresElement))
                            {
                                dimensionScores = JsonSerializer.Deserialize<Dictionary<string, int>>(scoresElement.GetRawText());
                            }
                        }
                    }
                    catch { /* Ignore */ }
                }

                var categoryCode = session.Test.Category?.CategoryCode ?? "GENERAL";
                var personalityType = await GetPersonalityTypeDetailsAsync(session.ResultTypeCode, categoryCode);

                var totalQuestions = await _context.Questions.CountAsync(q => q.TestId == session.TestId);
                var answeredQuestions = await _context.UserAnswers.CountAsync(a => a.SessionId == sessionId);

                var result = new TestSessionViewModel
                {
                    SessionId = session.SessionId,
                    TestId = session.TestId,
                    TestName = session.Test.TestName,
                    UserId = session.UserId,
                    StartedAt = session.StartedAt,
                    CompletedAt = session.CompletedAt,
                    IsCompleted = session.IsCompleted,
                    TotalScore = session.TotalScore,
                    ResultTypeCode = session.ResultTypeCode,
                    TimeSpent = timeSpent,
                    TotalQuestions = totalQuestions, 
                    AnsweredQuestions = answeredQuestions,
                    CategoryCode = categoryCode,
                    ResultSummary = session.ResultTypeCode != null ? $"Kết quả: {session.ResultTypeCode}" : "Hoàn thành",
                    DimensionScores = dimensionScores ?? new Dictionary<string, int>(),
                    PersonalityType = personalityType,
                    DetailedResults = null
                };

                if (result.CategoryCode.ToUpper() == "VARK" && dimensionScores != null && dimensionScores.Any())
                {
                    var varkTypes = await _context.PersonalityTypes
                        .Where(p => p.Category.CategoryCode == "VARK")
                        .ToListAsync();

                    var totalPoints = dimensionScores.Sum(x => x.Value);
                    if (totalPoints == 0) totalPoints = 1;

                    result.DetailedResults = new List<DimensionDetailDto>();

                    foreach (var type in varkTypes)
                    {
                        int score = dimensionScores.GetValueOrDefault(type.TypeCode, 0);
                        double percent = Math.Round((double)score / totalPoints * 100, 1);

                        result.DetailedResults.Add(new DimensionDetailDto
                        {
                            TypeCode = type.TypeCode,
                            TypeName = type.TypeName,
                            Description = type.Description,
                            Score = score,
                            Percentage = percent,
                            Strengths = ParseJsonArray(type.Strengths),
                            Weaknesses = ParseJsonArray(type.Weaknesses),
                            Tools = ParseJsonArray(type.LearningTips),
                            Methods = ParseJsonArray(type.Advice)
                        });
                    }
                    result.DetailedResults = result.DetailedResults.OrderByDescending(x => x.Score).ToList();
                }
                // ==================== HOLLAND (RIASEC) TEST - XEM LẠI KẾT QUẢ ====================
                else if ((result.CategoryCode.ToUpper() == "HOLLAND" || result.CategoryCode.ToUpper() == "CAREER") 
                         && dimensionScores != null && dimensionScores.Any())
                {
                    result.DetailedResults = new List<DimensionDetailDto>();

                    // Danh sách 6 chiều Holland
                    var hollandDimensions = new Dictionary<string, string>
                    {
                        { "R", "Realistic - Thực tế" },
                        { "I", "Investigative - Nghiên cứu" },
                        { "A", "Artistic - Nghệ thuật" },
                        { "S", "Social - Xã hội" },
                        { "E", "Enterprising - Doanh nghiệp" },
                        { "C", "Conventional - Truyền thống" }
                    };

                    // Tính tổng điểm
                    int totalPoints = dimensionScores.Sum(x => x.Value);
                    if (totalPoints == 0) totalPoints = 1;

                    // Tạo detailed results cho 6 chiều
                    foreach (var dimension in hollandDimensions)
                    {
                        string code = dimension.Key;
                        string name = dimension.Value;
                        int score = dimensionScores.GetValueOrDefault(code, 0);
                        double percent = Math.Round((double)score / totalPoints * 100, 1);

                        // Lấy thông tin từ database (nếu có)
                        var typeInfo = await _context.PersonalityTypes
                            .FirstOrDefaultAsync(p => p.TypeCode == code && p.Category.CategoryCode == "HOLLAND");

                        result.DetailedResults.Add(new DimensionDetailDto
                        {
                            TypeCode = code,
                            TypeName = name,
                            Description = typeInfo?.Description ?? GetHollandDescription(code),
                            Score = score,
                            Percentage = percent,
                            Strengths = typeInfo != null ? ParseJsonArray(typeInfo.Strengths) : GetHollandStrengths(code),
                            Weaknesses = typeInfo != null ? ParseJsonArray(typeInfo.Weaknesses) : new List<string>(),
                            Tools = typeInfo != null ? ParseJsonArray(typeInfo.LearningTips) : GetHollandCareerPaths(code),
                            Methods = typeInfo != null ? ParseJsonArray(typeInfo.Advice) : new List<string>()
                        });
                    }

                    // Sắp xếp theo điểm từ cao xuống thấp
                    result.DetailedResults = result.DetailedResults.OrderByDescending(x => x.Score).ToList();
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test session {SessionId}", sessionId);
                return null;
            }
        }

        public async Task<List<TestSessionViewModel>> GetUserTestHistoryAsync(Guid userId, Guid? testId = null)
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

        private async Task<PersonalityTypeResultDto?> GetPersonalityTypeDetailsAsync(string? typeCode, string? categoryCode = null)
        {
            if (string.IsNullOrEmpty(typeCode)) return null;

            // Với Holland test, ResultTypeCode là "RAC" (3 chữ cái), lấy chữ đầu tiên
            if (!string.IsNullOrEmpty(categoryCode) && 
                (categoryCode.ToUpper() == "HOLLAND" || categoryCode.ToUpper() == "CAREER"))
            {
                typeCode = typeCode.Substring(0, 1); // Lấy chữ cái đầu tiên (R, I, A, S, E, C)
            }

            // Query với filter theo CategoryCode để tránh xung đột TypeCode
            var query = _context.PersonalityTypes.AsQueryable();
            
            if (!string.IsNullOrEmpty(categoryCode))
            {
                query = query.Where(p => p.TypeCode == typeCode && p.Category.CategoryCode == categoryCode.ToUpper());
            }
            else
            {
                query = query.Where(p => p.TypeCode == typeCode);
            }

            var personalityTypeEntity = await query.FirstOrDefaultAsync();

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
                DevelopmentAdvice = ParseJsonArray(personalityTypeEntity.Advice),
                LearningTip = ParseJsonArray(personalityTypeEntity.LearningTips),
                Advice = personalityTypeEntity.Advice,
                LearningTips = personalityTypeEntity.LearningTips
            };
        }

        /// <summary>
        /// Tính mã MBTI từ điểm các chiều (E/I, S/N, T/F, J/P)
        /// </summary>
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

        /// <summary>
        /// Tính mã Holland (RIASEC) từ điểm 6 chiều
        /// Lấy 3 chiều có điểm cao nhất để tạo mã 3 chữ cái
        /// Ví dụ: RIA, SAE, IAS, AES...
        /// </summary>
        private string CalculateHollandCode(Dictionary<string, int> dimensionScores)
        {
            // Danh sách 6 chiều Holland
            var hollandDimensions = new[] { "R", "I", "A", "S", "E", "C" };

            // Lấy điểm của từng chiều và sắp xếp từ cao xuống thấp
            var sortedDimensions = hollandDimensions
                .Select(dim => new
                {
                    Code = dim,
                    Score = dimensionScores.GetValueOrDefault(dim, 0)
                })
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.Code) // Nếu điểm bằng nhau thì sắp xếp theo alphabet
                .ToList();

            // Lấy 3 chiều cao nhất
            var top3 = sortedDimensions.Take(3).Select(x => x.Code);

            // Ghép thành mã Holland (ví dụ: RIA, SAE, IAS...)
            var hollandCode = string.Join("", top3);

            _logger.LogInformation("Holland scores: {Scores}", 
                string.Join(", ", sortedDimensions.Select(x => $"{x.Code}={x.Score}")));

            return hollandCode;
        }

        /// <summary>
        /// Mô tả mặc định cho các chiều Holland (dùng khi không có trong database)
        /// </summary>
        private string GetHollandDescription(string code)
        {
            return code switch
            {
                "R" => "Người thực tế, thích làm việc với tay, máy móc, công cụ. Thích các hoạt động ngoài trời và công việc kỹ thuật.",
                "I" => "Người nghiên cứu, thích tư duy, phân tích, giải quyết vấn đề. Thích khám phá và tìm hiểu kiến thức mới.",
                "A" => "Người nghệ thuật, sáng tạo, thích thể hiện bản thân qua nghệ thuật, âm nhạc, văn học. Đánh giá cao tính độc đáo.",
                "S" => "Người xã hội, thích giúp đỡ, dạy dạy, chăm sóc người khác. Thích làm việc trong môi trường hợp tác.",
                "E" => "Người doanh nghiệp, thích lãnh đạo, thuyết phục, bán hàng. Thích môi trường cạnh tranh và đạt được mục tiêu.",
                "C" => "Người truyền thống, thích tổ chức, sắp xếp, làm việc với dữ liệu và con số. Thích môi trường có cấu trúc rõ ràng.",
                _ => "Không có mô tả"
            };
        }

        /// <summary>
        /// Điểm mạnh mặc định cho các chiều Holland
        /// </summary>
        private List<string> GetHollandStrengths(string code)
        {
            return code switch
            {
                "R" => new List<string> 
                { 
                    "Kỹ năng thực hành tốt",
                    "Khéo léo với công cụ và máy móc",
                    "Thích làm việc ngoài trời",
                    "Giải quyết vấn đề kỹ thuật"
                },
                "I" => new List<string> 
                { 
                    "Tư duy phân tích mạnh",
                    "Khả năng nghiên cứu sâu",
                    "Tò mò và ham học hỏi",
                    "Giải quyết vấn đề phức tạp"
                },
                "A" => new List<string> 
                { 
                    "Sáng tạo và độc đáo",
                    "Thẩm mỹ cao",
                    "Tự do trong suy nghĩ",
                    "Khả năng biểu đạt tốt"
                },
                "S" => new List<string> 
                { 
                    "Kỹ năng giao tiếp tốt",
                    "Đồng cảm và quan tâm người khác",
                    "Làm việc nhóm hiệu quả",
                    "Khả năng lắng nghe"
                },
                "E" => new List<string> 
                { 
                    "Kỹ năng lãnh đạo",
                    "Tự tin và thuyết phục",
                    "Định hướng mục tiêu",
                    "Khả năng đàm phán"
                },
                "C" => new List<string> 
                { 
                    "Tổ chức và sắp xếp tốt",
                    "Chính xác và tỉ mỉ",
                    "Làm việc có hệ thống",
                    "Quản lý dữ liệu hiệu quả"
                },
                _ => new List<string>()
            };
        }

        /// <summary>
        /// Gợi ý nghề nghiệp mặc định cho các chiều Holland
        /// </summary>
        private List<string> GetHollandCareerPaths(string code)
        {
            return code switch
            {
                "R" => new List<string> 
                { 
                    "Kỹ sư cơ khí",
                    "Thợ điện",
                    "Kiến trúc sư xây dựng",
                    "Phi công",
                    "Thợ mộc",
                    "Kỹ thuật viên"
                },
                "I" => new List<string> 
                { 
                    "Nhà khoa học",
                    "Nhà nghiên cứu",
                    "Bác sĩ",
                    "Dược sĩ",
                    "Nhà phân tích dữ liệu",
                    "Kỹ sư phần mềm"
                },
                "A" => new List<string> 
                { 
                    "Họa sĩ",
                    "Nhạc sĩ",
                    "Nhà thiết kế",
                    "Nhà văn",
                    "Diễn viên",
                    "Nhiếp ảnh gia"
                },
                "S" => new List<string> 
                { 
                    "Giáo viên",
                    "Tư vấn viên",
                    "Nhân viên xã hội",
                    "Y tá",
                    "Huấn luyện viên",
                    "Nhà tâm lý học"
                },
                "E" => new List<string> 
                { 
                    "Doanh nhân",
                    "Nhà quản lý",
                    "Nhân viên bán hàng",
                    "Luật sư",
                    "Chính trị gia",
                    "Giám đốc marketing"
                },
                "C" => new List<string> 
                { 
                    "Kế toán",
                    "Thư ký",
                    "Nhân viên ngân hàng",
                    "Quản trị viên",
                    "Thủ quỹ",
                    "Nhân viên hành chính"
                },
                _ => new List<string>()
            };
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

        private async Task<bool> IsUserPremiumAsync(Guid userId)
        {
            return await _context.UserSubscriptions
                .AnyAsync(s => s.UserId == userId
                               && s.Status == "Active" 
                               && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow));
        }

    }
}
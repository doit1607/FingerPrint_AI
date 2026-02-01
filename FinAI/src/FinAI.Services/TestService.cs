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

                if (dimensionScores.Any())
                {
                    _logger.LogInformation("Dimension scores: {Scores}",
                        string.Join(", ", dimensionScores.Select(kv => $"{kv.Key}={kv.Value}")));
                }
                else
                {
                    _logger.LogWarning("⚠️ NO dimension scores! Cannot calculate MBTI type!");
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
                    DetailedResults = (categoryCode == "VARK") ? detailedResults : null,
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

                var personalityType = await GetPersonalityTypeDetailsAsync(session.ResultTypeCode);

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
                    CategoryCode = session.Test.Category?.CategoryCode ?? "GENERAL",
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
                DevelopmentAdvice = ParseJsonArray(personalityTypeEntity.Advice),
                LearningTip = ParseJsonArray(personalityTypeEntity.LearningTips),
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

        private async Task<bool> IsUserPremiumAsync(Guid userId)
        {
            return await _context.UserSubscriptions
                .AnyAsync(s => s.UserId == userId
                               && s.Status == "Active" 
                               && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow));
        }

    }
}
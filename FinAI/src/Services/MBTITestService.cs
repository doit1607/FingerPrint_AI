using FinAI.ViewModels;
using FinAI.Infrastructure.Models;
using FinAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class MBTITestService : IMBTITestService
    {
        private readonly FinAIDbContext _context;

        public MBTITestService(FinAIDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả câu hỏi cho test
        public async Task<List<MBTITestQuestionViewModel>> GetAllTestQuestionsAsync()
        {
            var questions = await _context.Mbtiquestions
                .Where(q => q.IsActive)
                .OrderBy(q => q.DisplayOrder)
                .Include(q => q.MbtianswerOptions)
                .ToListAsync();

            return questions.Select(q => new MBTITestQuestionViewModel
            {
                QuestionId = q.QuestionId,
                QuestionText = q.QuestionText,
                QuestionCategory = q.QuestionCategory,
                DisplayOrder = q.DisplayOrder,
                Options = q.MbtianswerOptions
                    .OrderBy(o => o.DisplayOrder)
                    .Select(o => new MBTIAnswerOptionViewModel
                    {
                        OptionId = o.OptionId,
                        OptionText = o.OptionText,
                        OptionValue = o.OptionValue,
                        ScoreValue = o.ScoreValue,
                        DisplayOrder = o.DisplayOrder
                    }).ToList()
            }).ToList();
        }

        public async Task<MBTITestResultViewModel?> GetPersonalityTypeByCodeAsync(string typeCode)
        {
            var personalityType = await _context.MbtipersonalityTypes
                .FirstOrDefaultAsync(t => t.TypeCode == typeCode);

            if (personalityType == null)
                return null;

            return MapToResultViewModel(personalityType);
        }

        public async Task<List<MBTITestResultViewModel>> GetAllPersonalityTypesAsync()
        {
            var types = await _context.MbtipersonalityTypes
                .OrderBy(t => t.TypeCode)
                .ToListAsync();

            return types.Select(t => MapToResultViewModel(t)).ToList();
        }

        public async Task<MBTITestSubmissionResponse> SubmitTestAsync(SubmitMBTITestViewModel model)
        {
            try
            {
                int userId = model.UserId ?? 1;

                var session = new MbtitestSession
                {
                    UserId = userId,
                    StartedAt = DateTime.Now.AddSeconds(-model.TimeSpent),
                    CompletedAt = DateTime.Now,
                    IsCompleted = true,
                    ScoreE = 0,
                    ScoreI = 0,
                    ScoreS = 0,
                    ScoreN = 0,
                    ScoreT = 0,
                    ScoreF = 0,
                    ScoreJ = 0,
                    ScoreP = 0
                };

                _context.MbtitestSessions.Add(session);
                await _context.SaveChangesAsync();

                // 2. Lưu câu trả lời và tính điểm
                var scores = new Dictionary<string, int>
                {
                    { "E", 0 }, { "I", 0 }, { "S", 0 }, { "N", 0 },
                    { "T", 0 }, { "F", 0 }, { "J", 0 }, { "P", 0 }
                };

                foreach (var answer in model.Answers)
                {
                    var option = await _context.MbtianswerOptions
                        .FirstOrDefaultAsync(o => o.OptionId == answer.Value);

                    if (option != null)
                    {
                        var userAnswer = new MbtiuserAnswer
                        {
                            SessionId = session.SessionId,
                            QuestionId = answer.Key,
                            OptionId = answer.Value,
                            AnsweredAt = DateTime.Now
                        };
                        _context.MbtiuserAnswers.Add(userAnswer);

                        if (scores.ContainsKey(option.OptionValue))
                        {
                            scores[option.OptionValue] += option.ScoreValue;
                        }
                    }
                }

                session.ScoreE = scores["E"];
                session.ScoreI = scores["I"];
                session.ScoreS = scores["S"];
                session.ScoreN = scores["N"];
                session.ScoreT = scores["T"];
                session.ScoreF = scores["F"];
                session.ScoreJ = scores["J"];
                session.ScoreP = scores["P"];

                string typeCode = 
                    (scores["E"] > scores["I"] ? "E" : "I") +
                    (scores["S"] > scores["N"] ? "S" : "N") +
                    (scores["T"] > scores["F"] ? "T" : "F") +
                    (scores["J"] > scores["P"] ? "J" : "P");

                session.ResultType = typeCode;

                await _context.SaveChangesAsync();

                var result = await GetPersonalityTypeByCodeAsync(typeCode);
                if (result != null)
                {
                    result.Scores = scores;
                }

                return new MBTITestSubmissionResponse
                {
                    Success = true,
                    Message = "Hoàn thành bài test thành công!",
                    SessionId = session.SessionId,
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new MBTITestSubmissionResponse
                {
                    Success = false,
                    Message = $"Có lỗi xảy ra: {ex.Message}",
                    SessionId = null,
                    Result = null
                };
            }
        }

        private MBTITestResultViewModel MapToResultViewModel(MbtipersonalityType type)
        {
            return new MBTITestResultViewModel
            {
                TypeCode = type.TypeCode,
                TypeName = type.TypeName,
                TypeNickname = type.TypeNickname ?? string.Empty,
                Description = type.Description ?? string.Empty,
                Strengths = ParseListField(type.Strengths),
                Weaknesses = ParseListField(type.Weaknesses),
                Careers = ParseListField(type.CareerPaths),
                WorkStyle = ParseListField(type.FamousPersons), // Tạm dùng FamousPersons cho WorkStyle
                IconClass = type.IconClass ?? string.Empty,
                ColorCode = type.ColorCode ?? string.Empty,
                Scores = new Dictionary<string, int>()
            };
        }

        private List<string> ParseListField(string? field)
        {
            if (string.IsNullOrWhiteSpace(field))
                return new List<string>();

            return field
                .Split(new[] { ',', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();
        }
    }
}

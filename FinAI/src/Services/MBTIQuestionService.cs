using FinAI.ViewModels;

namespace Services
{
    public class MBTIQuestionService : IMBTIQuestionService
    {
        // Mock data - Replace with actual database
        private static List<MBTIQuestionDto> _questions = new()
        {
            // E vs I questions (15 questions)
            new MBTIQuestionDto { Id = 1, Text = "Bạn thích tham gia các buổi gặp mặt xã giao?", Dimension = "EI", OrderIndex = 1, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 2, Text = "Bạn cảm thấy năng lượng sau khi giao lưu với nhiều người?", Dimension = "EI", OrderIndex = 2, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 3, Text = "Bạn thích làm việc một mình hơn là làm việc nhóm?", Dimension = "IE", OrderIndex = 3, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 4, Text = "Bạn dễ dàng chia sẻ suy nghĩ của mình với người lạ?", Dimension = "EI", OrderIndex = 4, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 5, Text = "Bạn thích suy ngẫm một mình trước khi hành động?", Dimension = "IE", OrderIndex = 5, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            
            // S vs N questions (15 questions)
            new MBTIQuestionDto { Id = 16, Text = "Bạn chú trọng vào các chi tiết cụ thể hơn là bức tranh tổng thể?", Dimension = "SN", OrderIndex = 16, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 17, Text = "Bạn thích làm việc với các ý tưởng trừu tượng?", Dimension = "NS", OrderIndex = 17, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 18, Text = "Bạn tin vào kinh nghiệm thực tế hơn là lý thuyết?", Dimension = "SN", OrderIndex = 18, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            
            // T vs F questions (15 questions)
            new MBTIQuestionDto { Id = 31, Text = "Bạn đưa ra quyết định dựa trên logic hơn là cảm xúc?", Dimension = "TF", OrderIndex = 31, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 32, Text = "Bạn quan tâm đến cảm xúc của người khác khi đưa ra quyết định?", Dimension = "FT", OrderIndex = 32, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            
            // J vs P questions (15 questions)
            new MBTIQuestionDto { Id = 46, Text = "Bạn thích lập kế hoạch trước cho mọi việc?", Dimension = "JP", OrderIndex = 46, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
            new MBTIQuestionDto { Id = 47, Text = "Bạn thích tùy cơ ứng biến hơn là làm theo kế hoạch?", Dimension = "PJ", OrderIndex = 47, CreatedAt = DateTime.Now.AddMonths(-6), IsActive = true },
        };

        public async Task<MBTIQuestionManagementViewModel> GetQuestionsAsync(int page, int pageSize, string searchTerm, string dimensionFilter)
        {
            await Task.Delay(100);

            var query = _questions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(q => q.Text.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            if (dimensionFilter != "All")
            {
                query = query.Where(q => q.Dimension == dimensionFilter);
            }

            var totalQuestions = query.Count();
            var totalPages = (int)Math.Ceiling(totalQuestions / (double)pageSize);

            var questions = query
                .OrderBy(q => q.OrderIndex)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Count questions by dimension
            var dimensionCounts = _questions
                .GroupBy(q => q.Dimension)
                .ToDictionary(g => g.Key, g => g.Count());

            return new MBTIQuestionManagementViewModel
            {
                Questions = questions,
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
            await Task.Delay(50);
            return _questions.FirstOrDefault(q => q.Id == id);
        }

        public async Task<bool> CreateQuestionAsync(CreateMBTIQuestionViewModel model)
        {
            await Task.Delay(100);

            var newQuestion = new MBTIQuestionDto
            {
                Id = _questions.Any() ? _questions.Max(q => q.Id) + 1 : 1,
                Text = model.Text,
                Dimension = model.Dimension,
                Answers = model.Answers,
                OrderIndex = model.OrderIndex > 0 ? model.OrderIndex : _questions.Count + 1,
                CreatedAt = DateTime.Now,
                IsActive = model.IsActive
            };

            _questions.Add(newQuestion);
            return true;
        }

        public async Task<bool> UpdateQuestionAsync(EditMBTIQuestionViewModel model)
        {
            await Task.Delay(100);

            var question = _questions.FirstOrDefault(q => q.Id == model.Id);
            if (question == null) return false;

            question.Text = model.Text;
            question.Dimension = model.Dimension;
            question.Answers = model.Answers;
            question.OrderIndex = model.OrderIndex;
            question.IsActive = model.IsActive;
            question.UpdatedAt = DateTime.Now;

            return true;
        }

        public async Task<bool> DeleteQuestionAsync(int id)
        {
            await Task.Delay(100);
            var question = _questions.FirstOrDefault(q => q.Id == id);
            if (question == null) return false;

            _questions.Remove(question);
            return true;
        }

        public async Task<bool> ToggleQuestionStatusAsync(int id)
        {
            await Task.Delay(100);
            var question = _questions.FirstOrDefault(q => q.Id == id);
            if (question == null) return false;

            question.IsActive = !question.IsActive;
            question.UpdatedAt = DateTime.Now;
            return true;
        }

        public async Task<bool> ReorderQuestionsAsync(List<int> questionIds)
        {
            await Task.Delay(100);

            for (int i = 0; i < questionIds.Count; i++)
            {
                var question = _questions.FirstOrDefault(q => q.Id == questionIds[i]);
                if (question != null)
                {
                    question.OrderIndex = i + 1;
                }
            }

            return true;
        }

        public async Task<List<MBTIQuestionDto>> GetAllActiveQuestionsAsync()
        {
            await Task.Delay(50);
            return _questions
                .Where(q => q.IsActive)
                .OrderBy(q => q.OrderIndex)
                .ToList();
        }
    }
}
using FinAI.ViewModels;

namespace Services
{
    public interface IMBTIQuestionService
    {
        Task<MBTIQuestionManagementViewModel> GetQuestionsAsync(int page, int pageSize, string searchTerm, string dimensionFilter);
        Task<MBTIQuestionDto?> GetQuestionByIdAsync(int id);
        Task<bool> CreateQuestionAsync(CreateMBTIQuestionViewModel model);
        Task<bool> UpdateQuestionAsync(EditMBTIQuestionViewModel model);
        Task<bool> DeleteQuestionAsync(int id);
        Task<bool> ToggleQuestionStatusAsync(int id);
        Task<bool> ReorderQuestionsAsync(List<int> questionIds);
        Task<List<MBTIQuestionDto>> GetAllActiveQuestionsAsync();
    }
}
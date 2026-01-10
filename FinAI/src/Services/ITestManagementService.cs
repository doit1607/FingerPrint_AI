using FinAI.ViewModels;

namespace Services
{
    public interface ITestManagementService
    {
        Task<TestManagementViewModel> GetTestsAsync(int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter, string difficultyFilter);
        Task<TestViewModel?> GetTestByIdAsync(int id);
        Task<bool> CreateTestAsync(CreateTestViewModel model);
        Task<bool> UpdateTestAsync(UpdateTestViewModel model);
        Task<bool> DeleteTestAsync(int id);
        Task<bool> ToggleTestStatusAsync(int id);
        Task<TestDetailViewModel?> GetTestDetailAsync(int testId, int page, int pageSize, string searchTerm, string categoryFilter);
        Task<List<TestCategoryViewModel>> GetCategoriesAsync();

        // Question Management
        Task<QuestionDetailViewModel?> GetQuestionByIdAsync(int questionId);
        Task<int> CreateQuestionAsync(CreateQuestionViewModel model);
        Task<bool> UpdateQuestionAsync(UpdateQuestionViewModel model);
        Task<bool> DeleteQuestionAsync(int questionId);
        Task<bool> ToggleQuestionStatusAsync(int questionId);
        Task<List<QuestionDetailViewModel>> GetQuestionsByTestIdAsync(int testId);

        // PersonalityType Management
        Task<PersonalityTypeManagementViewModel> GetPersonalityTypesAsync(
            int page, 
            int pageSize, 
            string? searchTerm = null, 
            int? categoryFilter = null);
        Task<PersonalityTypeViewModel?> GetPersonalityTypeByIdAsync(int id);
        Task<bool> CreatePersonalityTypeAsync(CreatePersonalityTypeViewModel model);
        Task<bool> UpdatePersonalityTypeAsync(UpdatePersonalityTypeViewModel model);
        Task<bool> DeletePersonalityTypeAsync(int id);
        
        // Submit Test & Get Result
        Task<TestResultViewModel> SubmitTestAsync(SubmitTestRequest request);
    }
}
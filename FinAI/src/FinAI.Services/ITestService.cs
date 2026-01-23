using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface ITestService
    {
        Task<TestManagementViewModel> GetTestsAsync(
            int page,
            int pageSize,
            string searchTerm,
            string categoryFilter);

        Task<TestViewModel?> GetTestByIdAsync(int id);
        Task<bool> CreateTestAsync(CreateTestViewModel model);
        Task<bool> UpdateTestAsync(UpdateTestViewModel model);
        Task<bool> DeleteTestAsync(int id);
        Task<bool> ToggleTestStatusAsync(int id);

        Task<TestDetailViewModel?> GetTestDetailAsync(
            int testId,
            int page,
            int pageSize,
            string searchTerm,
            string categoryFilter);

        Task<List<TestCategoryViewModel>> GetTestCategoriesAsync();

        #region Question Management

        Task<QuestionDetailViewModel?> GetQuestionByIdAsync(int questionId);
        Task<int> CreateQuestionAsync(CreateQuestionViewModel model);
        Task<bool> UpdateQuestionAsync(UpdateQuestionViewModel model);
        Task<bool> DeleteQuestionAsync(int questionId);
        Task<bool> ToggleQuestionStatusAsync(int questionId);
        Task<List<QuestionDetailViewModel>> GetQuestionsByTestIdAsync(int testId);

        #endregion

        #region PersonalityType Management

        Task<PersonalityTypeManagementViewModel> GetPersonalityTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            int? categoryFilter = null);

        Task<PersonalityTypeViewModel?> GetPersonalityTypeByIdAsync(int id);
        Task<bool> CreatePersonalityTypeAsync(CreatePersonalityTypeViewModel model);
        Task<bool> UpdatePersonalityTypeAsync(UpdatePersonalityTypeViewModel model);
        Task<bool> DeletePersonalityTypeAsync(int id);

        #endregion

        #region Test Submission & Results

        Task<TestResultViewModel> SubmitTestAsync(SubmitTestRequest request);
        Task<TestSessionViewModel?> GetTestSessionAsync(int sessionId);
        Task<List<TestSessionViewModel>> GetUserTestHistoryAsync(int userId, int? testId = null);

        #endregion

        #region VARK Styles Management

        Task<VARKStyleManagementViewModel> GetVARKStylesAsync(
            int page,
            int pageSize,
            string? searchTerm = null);

        Task<VARKStyleViewModel?> GetVARKStyleByIdAsync(int id);
        Task<bool> CreateVARKStyleAsync(CreateVARKStyleViewModel model);
        Task<bool> UpdateVARKStyleAsync(UpdateVARKStyleViewModel model);
        Task<bool> DeleteVARKStyleAsync(int id);
        Task<VARKStyleViewModel?> GetVARKStyleByCodeAsync(string styleCode);
        Task<List<VARKStyleViewModel>> GetAllVARKStylesAsync();

        #endregion
    }
}

using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface ITestService
    {
        Task<TestResultViewModel> SubmitTestAsync(SubmitTestRequest request);
        Task<TestSessionViewModel?> GetTestSessionAsync(int sessionId);
        Task<List<TestSessionViewModel>> GetUserTestHistoryAsync(int userId, int? testId = null);

    }
}

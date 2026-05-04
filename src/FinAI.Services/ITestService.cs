using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface ITestService
    {
        Task<TestResultViewModel> SubmitTestAsync(SubmitTestRequest request);
        Task<TestSessionViewModel?> GetTestSessionAsync(Guid sessionId);
        Task<List<TestSessionViewModel>> GetUserTestHistoryAsync(Guid userId, Guid? testId = null);

    }
}

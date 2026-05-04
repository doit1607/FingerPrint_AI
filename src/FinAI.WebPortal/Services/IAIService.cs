using FinAI.ViewModels;

namespace FinAI.WebPortal.Services
{
    public interface IAIService
    {
        Task<string> GenerateAnalysisAsync(TestResultViewModel result);
    }
}

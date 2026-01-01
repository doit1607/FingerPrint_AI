using FinAI.ViewModels;
using FinAI.Infrastructure.Models;

namespace Services
{
    public interface IMBTITestService
    {
        Task<List<MBTITestQuestionViewModel>> GetAllTestQuestionsAsync();
        Task<MBTITestResultViewModel?> GetPersonalityTypeByCodeAsync(string typeCode);
        Task<MBTITestSubmissionResponse> SubmitTestAsync(SubmitMBTITestViewModel model);
        Task<List<MBTITestResultViewModel>> GetAllPersonalityTypesAsync();
    }
}

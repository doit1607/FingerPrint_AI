using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IQuestionManagementService
    {
        Task<QuestionDetailViewModel?> GetQuestionByIdAsync(int questionId);
        Task<int> CreateQuestionAsync(CreateQuestionViewModel model);
        Task<bool> UpdateQuestionAsync(UpdateQuestionViewModel model);
        Task<bool> DeleteQuestionAsync(int questionId);
        Task<bool> ToggleQuestionStatusAsync(int questionId);
        Task<List<QuestionDetailViewModel>> GetQuestionsByTestIdAsync(int testId);
    }
}

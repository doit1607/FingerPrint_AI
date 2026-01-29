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
        Task<QuestionDetailViewModel?> GetQuestionByIdAsync(Guid questionId);
        Task<Guid> CreateQuestionAsync(CreateQuestionViewModel model);
        Task<bool> UpdateQuestionAsync(UpdateQuestionViewModel model);
        Task<bool> DeleteQuestionAsync(Guid questionId);
        Task<bool> ToggleQuestionStatusAsync(Guid questionId);
        Task<List<QuestionDetailViewModel>> GetQuestionsByTestIdAsync(Guid testId);
    }
}

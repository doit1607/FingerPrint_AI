using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface ITestManagementService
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
    }
}

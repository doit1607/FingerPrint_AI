using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IPersonalityTypeService
    {
        Task<PersonalityTypeManagementViewModel> GetPersonalityTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            Guid? categoryFilter = null);

        Task<PersonalityTypeViewModel?> GetPersonalityTypeByIdAsync(Guid id);
        Task<bool> CreatePersonalityTypeAsync(CreatePersonalityTypeViewModel model);
        Task<bool> UpdatePersonalityTypeAsync(UpdatePersonalityTypeViewModel model);
        Task<bool> DeletePersonalityTypeAsync(Guid id);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IVarkStyleService
    {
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
    }
}

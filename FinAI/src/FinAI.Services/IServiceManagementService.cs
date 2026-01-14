using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IServiceManagementService
    {
        Task<ServiceManagementViewModel> GetServicesAsync(int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter);
        Task<ServiceDto?> GetServiceByIdAsync(int id);
        Task<bool> CreateServiceAsync(CreateServiceViewModel model);
        Task<bool> UpdateServiceAsync(EditServiceViewModel model);
        Task<bool> DeleteServiceAsync(int id);
        Task<bool> ToggleServiceStatusAsync(int id);
    }
}
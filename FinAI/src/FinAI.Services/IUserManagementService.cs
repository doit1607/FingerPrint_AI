using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IUserManagementService
    {
        Task<UserManagementViewModel> GetUsersAsync(int page, int pageSize, string searchTerm, string roleFilter, string statusFilter);
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task<bool> CreateUserAsync(CreateUserViewModel model);
        Task<bool> UpdateUserAsync(EditUserViewModel model);
        Task<bool> DeleteUserAsync(Guid id);
        //Task<bool> ToggleUserStatusAsync(Guid id);
    }
}
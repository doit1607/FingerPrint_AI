using FinAI.Infrastructure.Models;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IUserManagementService
    {
        Task<UserManagementViewModel> GetUsersAsync(int page, int pageSize,
            string searchTerm, string roleFilter, string statusFilter, Guid currentUserId);
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task<bool> CreateUserAsync(CreateUserViewModel model);
        Task<bool> UpdateUserAsync(EditUserViewModel model);
        Task<bool> DeleteUserAsync(Guid id);
        Task<PagedResult<User>> GetUserAsync(int page, int pageSize);
        //Task<bool> ToggleUserStatusAsync(Guid id);
    }
}
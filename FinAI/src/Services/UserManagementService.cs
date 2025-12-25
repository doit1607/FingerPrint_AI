using FinAI.ViewModels;

namespace Services
{
    public class UserManagementService : IUserManagementService
    {
        // Mock data - Thay thế bằng database context thực tế
        private static List<UserDto> _users = new()
        {
            new UserDto { Id = 1, FullName = "Admin User", Email = "admin@finai.com", Role = "Admin", Status = "Active", CreatedAt = DateTime.Now.AddMonths(-6), LastLogin = DateTime.Now },
            new UserDto { Id = 2, FullName = "John Doe", Email = "john@example.com", Role = "User", Status = "Active", CreatedAt = DateTime.Now.AddMonths(-3), LastLogin = DateTime.Now.AddDays(-2) },
            new UserDto { Id = 3, FullName = "Jane Smith", Email = "jane@example.com", Role = "Manager", Status = "Active", CreatedAt = DateTime.Now.AddMonths(-2), LastLogin = DateTime.Now.AddDays(-1) },
            new UserDto { Id = 4, FullName = "Bob Wilson", Email = "bob@example.com", Role = "User", Status = "Inactive", CreatedAt = DateTime.Now.AddMonths(-1), LastLogin = DateTime.Now.AddDays(-10) },
        };

        public async Task<UserManagementViewModel> GetUsersAsync(int page, int pageSize, string searchTerm, string roleFilter, string statusFilter)
        {
            await Task.Delay(100); // Simulate async operation

            var query = _users.AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u => u.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                        u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            if (roleFilter != "All")
            {
                query = query.Where(u => u.Role == roleFilter);
            }

            if (statusFilter != "All")
            {
                query = query.Where(u => u.Status == statusFilter);
            }

            var totalUsers = query.Count();
            var totalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);

            var users = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new UserManagementViewModel
            {
                Users = users,
                TotalUsers = totalUsers,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                RoleFilter = roleFilter,
                StatusFilter = statusFilter
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            await Task.Delay(50);
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public async Task<bool> CreateUserAsync(CreateUserViewModel model)
        {
            await Task.Delay(100);
            
            var newUser = new UserDto
            {
                Id = _users.Max(u => u.Id) + 1,
                FullName = model.FullName,
                Email = model.Email,
                Role = model.Role,
                Status = model.Status,
                CreatedAt = DateTime.Now,
                LastLogin = null
            };

            _users.Add(newUser);
            return true;
        }

        public async Task<bool> UpdateUserAsync(EditUserViewModel model)
        {
            await Task.Delay(100);
            
            var user = _users.FirstOrDefault(u => u.Id == model.Id);
            if (user == null) return false;

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.Status = model.Status;

            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            await Task.Delay(100);
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            _users.Remove(user);
            return true;
        }

        public async Task<bool> ToggleUserStatusAsync(int id)
        {
            await Task.Delay(100);
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            user.Status = user.Status == "Active" ? "Inactive" : "Active";
            return true;
        }
    }
}
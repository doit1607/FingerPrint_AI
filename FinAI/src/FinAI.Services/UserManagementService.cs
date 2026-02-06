using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace FinAI.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly FinAIDbContext _context;

        public UserManagementService(FinAIDbContext context)
        {
            _context = context;
        }

        public async Task<UserManagementViewModel> GetUsersAsync(
    int page,
    int pageSize,
    string searchTerm,
    string roleFilter,
    string statusFilter,
    Guid currentUserId)
        {
            var query = _context.Users
                .Include(u => u.Role)
                .Include(u => u.UserSubscriptions)
                // ❌ LOẠI ADMIN ĐANG ĐĂNG NHẬP
                .Where(u => u.UserId != currentUserId)
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName).Contains(searchTerm) ||
                    u.Email.Contains(searchTerm));
            }

            // Role filter
            if (roleFilter != "All")
            {
                query = query.Where(u => u.Role.RoleName == roleFilter);
            }

            // Status filter
            if (statusFilter != "All")
            {
                bool isActive = statusFilter == "Active";
                query = query.Where(u => u.IsActive == isActive);
            }

            int totalUsers = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDto
                {
                    Id = u.UserId,
                    FullName = u.FirstName + " " + u.LastName,
                    Email = u.Email,
                    Role = u.Role.RoleName,
                    PhoneNumber = u.PhoneNumber,
                    Status = u.IsActive ? "Active" : "Inactive",
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLoginAt,
                    AvatarUrl = u.AvatarUrl ?? "/images/default-avatar.png",
                    SubscriptionStatus = u.UserSubscriptions.Any(s => 
                        s.Status == "Active" && 
                        (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow)) 
                        ? "Premium" : "Free",
                    SubscriptionExpiresAt = u.UserSubscriptions
                        .Where(s => s.Status == "Active" && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow))
                        .OrderByDescending(s => s.ExpiresAt)
                        .Select(s => s.ExpiresAt)
                        .FirstOrDefault()
                })
                .ToListAsync();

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


        public async Task<UserDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null) return null;

            return new UserDto
            {
                Id = user.UserId,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = user.Role.RoleName,
                PhoneNumber = user.PhoneNumber,
                Status = user.IsActive ? "Active" : "Inactive",
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLoginAt,
                AvatarUrl = user.AvatarUrl ?? "/images/default-avatar.png"
            };
        }

        public async Task<bool> CreateUserAsync(CreateUserViewModel model)
        {
            // check mail exists
            var existingUser = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (existingUser) return false;
            // Tách họ tên
            var nameParts = model.FullName.Trim().Split(' ', 2);
            var firstName = nameParts[0];
            var lastName = nameParts.Length > 1 ? nameParts[1] : "";
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == model.Role);
            if (role == null) return false;

            var hasher = new PasswordHasher<User>();
            var defaultPassword = "123456";
            var passwordHash = hasher.HashPassword(null!, defaultPassword);

            var user = new User
            {
                Email = model.Email,
                PasswordHash = passwordHash,
                FirstName = firstName,
                LastName = lastName,
                RoleId = role.RoleId,
                IsActive = model.Status == "Active",
                EmailConfirmed = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                AvatarUrl = "/images/default-avatar.png"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
            // tra ve UserDto sau khi tao
            //return newUser = new UserDto
            //{
            //    Id = _context.Users.Max(u => u.UserId) + 1,
            //    FullName = model.FullName,
            //    Email = model.Email,
            //    Role = model.Role,
            //    Status = model.Status,
            //    CreatedAt = DateTime.Now,
            //    LastLogin = null
            //};
        }

        public async Task<bool> UpdateUserAsync(EditUserViewModel model)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == model.Id);
            if (user == null) return false;

            // Check email trùng (trừ chính nó)
            var emailExists = await _context.Users.AnyAsync(u =>
                u.Email == model.Email && u.UserId != model.Id);

            if (emailExists) return false;

            // Tách họ tên
            var parts = model.FullName.Trim().Split(' ', 2);
            user.FirstName = parts[0];
            user.LastName = parts.Length > 1 ? parts[1] : "";

            user.Email = model.Email;

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == model.Role);
            if (role == null) return false;

            user.RoleId = role.RoleId;
            user.IsActive = model.Status == "Active";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null) return false;

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        //public async Task<bool> ToggleUserStatusAsync(Guid id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null) return false;

        //    user.IsActive = !user.IsActive;
        //    user.UpdatedAt = DateTime.UtcNow;

        //    await _context.SaveChangesAsync();
        //    return true;
        //}
        public async Task<PagedResult<User>> GetUserAsync(int page, int pageSize)
        {
            var query = _context.Users.AsQueryable();
            int totalItems = await query.CountAsync();
            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return new PagedResult<User>
            {
                Items = users,
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }
    }
}
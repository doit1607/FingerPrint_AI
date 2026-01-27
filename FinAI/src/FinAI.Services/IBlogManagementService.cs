using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IBlogManagementService
    {
        Task<BlogManagementViewModel> GetBlogPostsAsync(int page,
            int pageSize, string searchTerm, string categoryFilter,
            string statusFilter, string sortBy);
        Task<BlogPostDto?> GetBlogPostByIdAsync(int id);
        Task<bool> CreateBlogPostAsync(CreateBlogPostViewModel model);
        Task<bool> UpdateBlogPostAsync(EditBlogPostViewModel model);
        Task<bool> DeleteBlogPostAsync(int id);
        Task<bool> ToggleFeaturedAsync(int id);
        Task<bool> PublishBlogPostAsync(int id);
        Task<BlogDetailViewModel> GetBlogPostDetailAsync(int id, int? currentUserId);

        Task<List<BlogPostCategoryViewModel>> GetBlogPostCategoriesAsync();

    }
}
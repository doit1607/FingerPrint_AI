using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IBlogManagementService
    {
        Task<BlogManagementViewModel> GetBlogPostsAsync(int page,
            int pageSize, string searchTerm, string categoryFilter,
            string statusFilter, string sortBy);
        Task<BlogPostDto?> GetBlogPostByIdAsync(Guid id);
        Task<bool> CreateBlogPostAsync(CreateBlogPostViewModel model);
        Task<bool> UpdateBlogPostAsync(EditBlogPostViewModel model);
        Task<bool> DeleteBlogPostAsync(Guid id);
        Task<bool> ToggleFeaturedAsync(Guid id);
        Task<bool> PublishBlogPostAsync(Guid id);
        Task<BlogDetailViewModel> GetBlogPostDetailAsync(Guid id, Guid? currentUserId);

        Task<List<BlogPostCategoryViewModel>> GetBlogPostCategoriesAsync();

    }
}
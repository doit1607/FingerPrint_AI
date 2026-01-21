using FinAI.Infrastructure.Data;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public class BlogManagementService : IBlogManagementService
    {

        private readonly FinAIDbContext _context;
        public BlogManagementService(FinAIDbContext context)
        {
            _context = context;
        }

        public Task<BlogManagementViewModel> GetBlogPostsAsync(int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter, string sortBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CreateBlogPostAsync(CreateBlogPostViewModel model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteBlogPostAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<BlogPostDto?> GetBlogPostByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> PublishBlogPostAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ToggleFeaturedAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateBlogPostAsync(EditBlogPostViewModel model)
        {
            throw new NotImplementedException();
        }
    }
}
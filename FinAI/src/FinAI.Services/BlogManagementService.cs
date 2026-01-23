using FinAI.Infrastructure.Data;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinAI.Services
{
    public class BlogManagementService : IBlogManagementService
    {

        private readonly FinAIDbContext _context;
        public BlogManagementService(FinAIDbContext context)
        {
            _context = context;
        }

        public async Task<BlogManagementViewModel> GetBlogPostsAsync(
            int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter, string sortBy)
        {
            var query = _context.BlogPosts
                .Include(x => x.Author)
                .Include(x => x.Category)
                .Include(x => x.BlogComments)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x => x.Title.Contains(searchTerm) || x.Content.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(categoryFilter) && categoryFilter != "All")
            {
                query = query.Where(x => x.Category.CategoryName == categoryFilter);
            }

            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                query = query.Where(x => x.Status == statusFilter);
            }

            query = sortBy switch
            {
                "Latest" => query.OrderByDescending(x => x.PublishedAt ?? x.CreatedAt),
                "Popular" => query.OrderByDescending(x => x.ViewCount),
                "Featured" => query.OrderByDescending(x => x.IsFeatured),
                _ => query.OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
            };

            var totalPosts = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalPosts / (double)pageSize);

            var posts = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new BlogPostDto
                {
                    PostId = x.PostId,
                    CategoryId = x.CategoryId,
                    AuthorId = x.AuthorId,
                    Title = x.Title,
                    Slug = x.Slug,
                    Excerpt = x.Excerpt,
                    Content = x.Content,
                    FeaturedImageUrl = x.FeaturedImageUrl,
                    ReadTime = x.ReadTime,
                    CategoryName = x.Category.CategoryName,
                    AuthorName = x.Author.FirstName + " " + x.Author.LastName,
                    Status = x.Status,
                    ViewCount = x.ViewCount,
                    LikeCount = x.LikeCount,
                    CommentCount = x.BlogComments.Count,
                    IsFeatured = x.IsFeatured,
                    PublishedAt = x.PublishedAt,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();

            return new BlogManagementViewModel
            {
                Posts = posts,
                TotalPosts = totalPosts,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                CategoryFilter = categoryFilter,
                StatusFilter = statusFilter,
                SortBy = sortBy
            };
        }
        public async Task<bool> CreateBlogPostAsync(CreateBlogPostViewModel model)
        {
            var category = await _context.BlogCategories
                .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId);
            if (category == null)
                return false;

            var author = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == model.AuthorId);
            if (author == null)
                return false;

            string slug = GenerateSlug(model.Title);

            var post = new Infrastructure.Models.BlogPost
            {
                CategoryId = model.CategoryId,
                AuthorId = model.AuthorId,
                Title = model.Title,
                Slug = slug,
                Excerpt = model.Excerpt,
                Content = model.Content,
                FeaturedImageUrl = model.FeaturedImageUrl,
                ReadTime = model.ReadTime,
                Status = model.Status,
                IsFeatured = model.IsFeatured,
                PublishedAt = model.PublishedAt,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ViewCount = 0,
                LikeCount = 0
            };

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();
            return true;
        }


        public Task<bool> DeleteBlogPostAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<BlogPostDto?> GetBlogPostByIdAsync(int id)
        {
            var post = await _context.BlogPosts
                .Include(x => x.Author)
                .Include(x => x.Category)
                .Include(x => x.BlogComments)
                .FirstOrDefaultAsync(x => x.PostId == id);

            if (post == null)
                return null;

            return new BlogPostDto
            {
                PostId = post.PostId,
                CategoryId = post.CategoryId,
                AuthorId = post.AuthorId,
                Title = post.Title,
                Slug = post.Slug,
                Excerpt = post.Excerpt,
                Content = post.Content,
                FeaturedImageUrl = post.FeaturedImageUrl,
                ReadTime = post.ReadTime,
                CategoryName = post.Category.CategoryName,
                AuthorName = post.Author.FirstName + " " + post.Author.LastName,
                Status = post.Status,
                ViewCount = post.ViewCount,
                LikeCount = post.LikeCount,
                CommentCount = post.BlogComments.Count,
                IsFeatured = post.IsFeatured,
                PublishedAt = post.PublishedAt,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt
            };
        }

        public Task<bool> PublishBlogPostAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ToggleFeaturedAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateBlogPostAsync(EditBlogPostViewModel model)
        {
            var post = await _context.BlogPosts.FirstOrDefaultAsync(x => x.PostId == model.PostId);
            if (post == null)
                return false;

            post.Title = model.Title;
            post.Excerpt = model.Excerpt;
            post.Content = model.Content;
            post.FeaturedImageUrl = model.FeaturedImageUrl;
            post.ReadTime = model.ReadTime;
            post.Status = model.Status;
            post.IsFeatured = model.IsFeatured;
            post.PublishedAt = model.PublishedAt;
            post.CategoryId = model.CategoryId;
            post.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<BlogPostCategoryViewModel>> GetBlogPostCategoriesAsync()
        {
            try
            {
                return await _context.BlogCategories
                    .Where(c => c.IsActive)
                    .Select(c => new BlogPostCategoryViewModel
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName,
                        Description = c.Description,
                        IsActive = c.IsActive
                    })
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private string GenerateSlug(string text)
        {
            text = text.ToLower().Trim();
            text = System.Text.RegularExpressions.Regex.Replace(text, "[áàảãạăắằẳẵặâấầẩẫậ]", "a");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[éèẻẽẹêếềểễệ]", "e");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[íìỉĩị]", "i");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[óòỏõọôốồổỗộơớờởỡợ]", "o");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[úùủũụưứừửữự]", "u");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[ýỳỷỹỵ]", "y");
            text = System.Text.RegularExpressions.Regex.Replace(text, "đ", "d");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", "-");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\-]", "");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"-+", "-");
            return text.Trim('-');
        }
    }
}
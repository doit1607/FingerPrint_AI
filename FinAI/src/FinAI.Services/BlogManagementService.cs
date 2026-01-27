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

                if (statusFilter == "Published")
                {
                    var now = DateTime.UtcNow;
                    query = query.Where(x => x.Status == "Published" ||
                                            (x.Status == "Scheduled" && x.PublishedAt <= now));
                }
                else
                {
                    query = query.Where(x => x.Status == statusFilter);
                }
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


        public async Task<bool> DeleteBlogPostAsync(Guid id)
        {
            var post = await _context.BlogPosts.FirstOrDefaultAsync(x => x.PostId == id);
            if (post == null) return false;

            _context.BlogPosts.Remove(post);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<BlogPostDto?> GetBlogPostByIdAsync(Guid id)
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

        public async Task<bool> PublishBlogPostAsync(Guid id)
        {
            var post = await _context.BlogPosts.FirstOrDefaultAsync(x => x.PostId == id);
            if (post == null) return false;

            post.Status = "Published";

            if (post.PublishedAt == null)
            {
                post.PublishedAt = DateTime.UtcNow;
            }

            post.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleFeaturedAsync(Guid id)
        {
            var post = await _context.BlogPosts.FirstOrDefaultAsync(x => x.PostId == id);

            if (post == null) return false;

            post.IsFeatured = !post.IsFeatured;

            post.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateBlogPostAsync(EditBlogPostViewModel model)
        {
            var post = await _context.BlogPosts.FirstOrDefaultAsync(x => x.PostId == model.PostId);
            if (post == null) return false;


            var categoryExists = await _context.BlogCategories.AnyAsync(c => c.CategoryId == model.CategoryId);
            if (!categoryExists)
            {

                return false;
            }

            post.Title = model.Title;
            post.Excerpt = model.Excerpt;
            post.Content = model.Content;
            post.FeaturedImageUrl = model.FeaturedImageUrl;
            post.ReadTime = model.ReadTime;
            post.Status = model.Status;
            post.IsFeatured = model.IsFeatured;
            post.CategoryId = model.CategoryId;

           
            if (model.PublishedAt != null)
            {
                post.PublishedAt = model.PublishedAt;
            }
            else if (model.Status == "Published" && post.PublishedAt == null)
            {
                post.PublishedAt = DateTime.UtcNow;
            }

            post.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi Update Blog: " + ex.Message);
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine("Chi tiết lỗi: " + ex.InnerException.Message);
                }
                throw; 
            }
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

        public async Task<BlogDetailViewModel> GetBlogPostDetailAsync(Guid id, Guid? currentUserId)
        {
            // 1. Lấy bài viết (Khớp với Entity bạn gửi)
            var post = await _context.BlogPosts
                .Include(p => p.Category)
                .Include(p => p.Author)
                .Include(p => p.BlogComments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.PostId == id);

            if (post == null) return null;

            // 2. Tăng lượt xem (Entity có ViewCount -> OK)
            post.ViewCount += 1;
            await _context.SaveChangesAsync();

            // 3. Xử lý Comment
            var allComments = post.BlogComments.Select(c => new BlogCommentDto
            {
                Id = c.CommentId,
                ParentCommentId = c.ParentCommentId,
                Content = c.Content,
                UserName = c.User != null ? $"{c.User.FirstName} {c.User.LastName}" : "Ẩn danh",
                UserAvatar = c.User?.AvatarUrl,
                CreatedAt = c.CreatedAt,
                Likes = 0, // Bảng Comment chưa có Likes, tạm để 0
                IsAuthor = c.UserId == post.AuthorId,
                CanEdit = currentUserId.HasValue && c.UserId == currentUserId.Value,
                CanDelete = currentUserId.HasValue && (c.UserId == currentUserId.Value)
            }).OrderByDescending(c => c.CreatedAt).ToList();

            var rootComments = allComments.Where(c => c.ParentCommentId == null).ToList();
            foreach (var root in rootComments)
            {
                root.Replies = allComments.Where(c => c.ParentCommentId == root.Id).OrderBy(c => c.CreatedAt).ToList();
            }

            // 4. Lấy bài liên quan
            var relatedPosts = await _context.BlogPosts
                .Where(p => p.CategoryId == post.CategoryId && p.PostId != id && p.Status == "Published")
                .OrderByDescending(p => p.PublishedAt)
                .Take(3)
                .Select(p => new RelatedPostDto
                {
                    Id = p.PostId,
                    Title = p.Title,
                    Category = p.Category.CategoryName,
                    FeaturedImage = p.FeaturedImageUrl, // Map: Entity.FeaturedImageUrl -> DTO.FeaturedImage
                    PublishedAt = p.PublishedAt
                }).ToListAsync();

            // 5. Đóng gói ViewModel
            return new BlogDetailViewModel
            {
                Post = new BlogPostDetailDto
                {
                    Id = post.PostId,
                    Title = post.Title,
                    Content = post.Content,
                    Excerpt = post.Excerpt ?? "", 
                    FeaturedImage = post.FeaturedImageUrl,
                    Category = post.Category.CategoryName,
                    AuthorName = $"{post.Author.FirstName} {post.Author.LastName}",
                    PublishedAt = post.PublishedAt,
                    UpdatedAt = post.UpdatedAt,
                    Views = post.ViewCount, 
                },
                Comments = rootComments,
                TotalComments = allComments.Count,
                RelatedPosts = relatedPosts
            };
        }
    }
}
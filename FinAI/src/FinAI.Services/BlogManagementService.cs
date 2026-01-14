using FinAI.ViewModels;

namespace FinAI.Services
{
    public class BlogManagementService : IBlogManagementService
    {
        // Mock data
        private static List<BlogPostDto> _posts = new()
        {
            new BlogPostDto
            {
                Id = 1,
                Title = "The Future of AI in Financial Planning",
                Slug = "future-ai-financial-planning",
                Excerpt = "Discover how artificial intelligence is revolutionizing the way we approach financial planning and investment strategies.",
                Content = "<p>Full article content here...</p>",
                FeaturedImage = "https://via.placeholder.com/800x400/667eea/ffffff?text=AI+Finance",
                Category = "AI & Technology",
                Tags = new List<string> { "AI", "FinTech", "Investment" },
                AuthorName = "Admin User",
                AuthorAvatar = "https://via.placeholder.com/50",
                Status = "Published",
                Views = 1250,
                Likes = 87,
                Comments = 23,
                CreatedAt = DateTime.Now.AddMonths(-2),
                PublishedAt = DateTime.Now.AddMonths(-2),
                UpdatedAt = DateTime.Now.AddDays(-5),
                IsFeatured = true
            },
            new BlogPostDto
            {
                Id = 2,
                Title = "Top 10 Investment Strategies for 2024",
                Slug = "top-10-investment-strategies-2024",
                Excerpt = "Expert insights on the best investment strategies to maximize your returns in the upcoming year.",
                Content = "<p>Full article content here...</p>",
                FeaturedImage = "https://via.placeholder.com/800x400/4CAF50/ffffff?text=Investment",
                Category = "Investment",
                Tags = new List<string> { "Investment", "Strategy", "2024" },
                AuthorName = "Admin User",
                AuthorAvatar = "https://via.placeholder.com/50",
                Status = "Published",
                Views = 2340,
                Likes = 156,
                Comments = 45,
                CreatedAt = DateTime.Now.AddMonths(-1),
                PublishedAt = DateTime.Now.AddMonths(-1),
                UpdatedAt = DateTime.Now.AddDays(-3),
                IsFeatured = true
            },
            new BlogPostDto
            {
                Id = 3,
                Title = "Understanding Cryptocurrency Markets",
                Slug = "understanding-cryptocurrency-markets",
                Excerpt = "A comprehensive guide to navigating the volatile world of cryptocurrency trading.",
                Content = "<p>Full article content here...</p>",
                FeaturedImage = "https://via.placeholder.com/800x400/FF9800/ffffff?text=Crypto",
                Category = "Cryptocurrency",
                Tags = new List<string> { "Crypto", "Bitcoin", "Trading" },
                AuthorName = "Admin User",
                AuthorAvatar = "https://via.placeholder.com/50",
                Status = "Published",
                Views = 890,
                Likes = 64,
                Comments = 18,
                CreatedAt = DateTime.Now.AddDays(-20),
                PublishedAt = DateTime.Now.AddDays(-20),
                UpdatedAt = DateTime.Now.AddDays(-7),
                IsFeatured = false
            },
            new BlogPostDto
            {
                Id = 4,
                Title = "Tax Planning Tips for Small Business Owners",
                Slug = "tax-planning-tips-small-business",
                Excerpt = "Essential tax strategies every small business owner should know to minimize liabilities.",
                Content = "<p>Full article content here...</p>",
                FeaturedImage = "https://via.placeholder.com/800x400/F44336/ffffff?text=Tax+Planning",
                Category = "Tax & Legal",
                Tags = new List<string> { "Tax", "Business", "Planning" },
                AuthorName = "Admin User",
                AuthorAvatar = "https://via.placeholder.com/50",
                Status = "Draft",
                Views = 0,
                Likes = 0,
                Comments = 0,
                CreatedAt = DateTime.Now.AddDays(-5),
                PublishedAt = null,
                UpdatedAt = DateTime.Now.AddDays(-2),
                IsFeatured = false
            },
            new BlogPostDto
            {
                Id = 5,
                Title = "Building a Diversified Investment Portfolio",
                Slug = "building-diversified-investment-portfolio",
                Excerpt = "Learn the fundamentals of portfolio diversification and risk management.",
                Content = "<p>Full article content here...</p>",
                FeaturedImage = "https://via.placeholder.com/800x400/2196F3/ffffff?text=Portfolio",
                Category = "Investment",
                Tags = new List<string> { "Portfolio", "Diversification", "Risk" },
                AuthorName = "Admin User",
                AuthorAvatar = "https://via.placeholder.com/50",
                Status = "Scheduled",
                Views = 0,
                Likes = 0,
                Comments = 0,
                CreatedAt = DateTime.Now.AddDays(-3),
                PublishedAt = DateTime.Now.AddDays(7),
                UpdatedAt = DateTime.Now.AddDays(-1),
                IsFeatured = false
            }
        };

        public async Task<BlogManagementViewModel> GetBlogPostsAsync(int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter, string sortBy)
        {
            await Task.Delay(100);

            var query = _posts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => p.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                        p.Excerpt.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            if (categoryFilter != "All")
            {
                query = query.Where(p => p.Category == categoryFilter);
            }

            if (statusFilter != "All")
            {
                query = query.Where(p => p.Status == statusFilter);
            }

            query = sortBy switch
            {
                "Latest" => query.OrderByDescending(p => p.CreatedAt),
                "Oldest" => query.OrderBy(p => p.CreatedAt),
                "MostViewed" => query.OrderByDescending(p => p.Views),
                "MostLiked" => query.OrderByDescending(p => p.Likes),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalPosts = query.Count();
            var totalPages = (int)Math.Ceiling(totalPosts / (double)pageSize);

            var posts = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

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

        public async Task<BlogPostDto?> GetBlogPostByIdAsync(int id)
        {
            await Task.Delay(50);
            return _posts.FirstOrDefault(p => p.Id == id);
        }

        public async Task<bool> CreateBlogPostAsync(CreateBlogPostViewModel model)
        {
            await Task.Delay(100);

            var newPost = new BlogPostDto
            {
                Id = _posts.Max(p => p.Id) + 1,
                Title = model.Title,
                Slug = GenerateSlug(model.Title),
                Excerpt = model.Excerpt,
                Content = model.Content,
                FeaturedImage = model.FeaturedImage,
                Category = model.Category,
                Tags = model.Tags,
                AuthorName = "Admin User",
                Status = model.Status,
                IsFeatured = model.IsFeatured,
                CreatedAt = DateTime.Now,
                PublishedAt = model.Status == "Published" ? DateTime.Now : model.SchedulePublishDate,
                Views = 0,
                Likes = 0,
                Comments = 0
            };

            _posts.Add(newPost);
            return true;
        }

        public async Task<bool> UpdateBlogPostAsync(EditBlogPostViewModel model)
        {
            await Task.Delay(100);

            var post = _posts.FirstOrDefault(p => p.Id == model.Id);
            if (post == null) return false;

            post.Title = model.Title;
            post.Slug = GenerateSlug(model.Title);
            post.Excerpt = model.Excerpt;
            post.Content = model.Content;
            post.FeaturedImage = model.FeaturedImage;
            post.Category = model.Category;
            post.Tags = model.Tags;
            post.Status = model.Status;
            post.IsFeatured = model.IsFeatured;
            post.UpdatedAt = DateTime.Now;

            if (model.Status == "Published" && post.PublishedAt == null)
            {
                post.PublishedAt = DateTime.Now;
            }
            else if (model.Status == "Scheduled")
            {
                post.PublishedAt = model.SchedulePublishDate;
            }

            return true;
        }

        public async Task<bool> DeleteBlogPostAsync(int id)
        {
            await Task.Delay(100);
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post == null) return false;

            _posts.Remove(post);
            return true;
        }

        public async Task<bool> ToggleFeaturedAsync(int id)
        {
            await Task.Delay(100);
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post == null) return false;

            post.IsFeatured = !post.IsFeatured;
            return true;
        }

        public async Task<bool> PublishBlogPostAsync(int id)
        {
            await Task.Delay(100);
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post == null) return false;

            post.Status = "Published";
            post.PublishedAt = DateTime.Now;
            return true;
        }

        private string GenerateSlug(string title)
        {
            return title.ToLower()
                .Replace(" ", "-")
                .Replace("&", "and")
                .Replace("?", "")
                .Replace("!", "");
        }
    }
}
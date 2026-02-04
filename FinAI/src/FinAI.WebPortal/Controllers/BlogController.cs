using FinAI.Infrastructure.Data;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    public class BlogController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly IBlogManagementService _blogService;

        public BlogController(FinAIDbContext context, IBlogManagementService blogService)
        {
            _context = context;
            _blogService = blogService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("Blog/GetPosts")]
        public async Task<IActionResult> GetPosts(
            int page = 1,
            int pageSize = 10,
            string searchTerm = "",
            string categoryFilter = "All",
            string statusFilter = "Published",
            string sortBy = "Latest")
        {
            var result = await _blogService.GetBlogPostsAsync(page, pageSize, searchTerm, categoryFilter, statusFilter, sortBy);
            return Ok(result.Posts);
        }

        [HttpGet]
        [Route("Blog/GetCategories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.BlogCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryName)
                .Select(c => new
                {
                    categoryId = c.CategoryId,
                    categoryName = c.CategoryName,
                    slug = c.CategorySlug,
                    description = c.Description
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet]
        [Route("Blog/GetFeaturedPost")]
        public async Task<IActionResult> GetFeaturedPost()
        {
            var post = await _context.BlogPosts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Where(p => p.IsFeatured == true && p.Status == "Published")
                .OrderByDescending(p => p.PublishedAt)
                .FirstOrDefaultAsync();

            if (post == null)
            {
                post = await _context.BlogPosts
                    .Include(p => p.Author)
                    .Include(p => p.Category)
                    .Where(p => p.Status == "Published")
                    .OrderByDescending(p => p.CreatedAt)
                    .FirstOrDefaultAsync();
            }

            if (post == null)
            {
                return Json(new { success = false, message = "Chưa có bài viết nào." });
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    postId = post.PostId,
                    title = post.Title,
                    excerpt = post.Excerpt,
                    featuredImageUrl = post.FeaturedImageUrl,
                    publishedAt = post.PublishedAt,
                    authorName = post.Author != null ? $"{post.Author.FirstName} {post.Author.LastName}" : "Admin",
                    categoryName = post.Category?.CategoryName
                }
            });
        }


        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            Guid? currentUserId = null;
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            var viewModel = await _blogService.GetBlogPostDetailAsync(id, currentUserId);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.IsAuthenticated = currentUserId.HasValue;
            if (viewModel.IsAuthenticated)
            {
                viewModel.CurrentUserName = HttpContext.Session.GetString("UserName") ?? User.Identity.Name ?? "Bạn";
            }

            return View(viewModel);
        }
    }
}
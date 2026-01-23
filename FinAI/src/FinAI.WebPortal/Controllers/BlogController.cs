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
        public async Task<IActionResult> GetPosts(
            int page = 1,
            int pageSize = 10,
            string searchTerm = "",
            string categoryFilter = "All",
            string statusFilter = "All",
            string sortBy = "Latest")
        {
            var result = await _blogService.GetBlogPostsAsync(page, pageSize, searchTerm, categoryFilter, statusFilter, sortBy);
            return Ok(result.Posts);
        }

        [HttpGet]
        public async Task<IActionResult> GetFeaturedPost()
        {
            var post = await _context.BlogPosts.Include(x => x.Author).Include(x => x.Category).Where(x => x.IsFeatured).OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
                .Select(x => new
                {
                    title = x.Title,
                    excerpt = x.Excerpt,
                    image = x.FeaturedImageUrl,
                    slug = x.Slug,
                    author = x.Author.FirstName + " " + x.Author.LastName,
                    publishedAt = x.PublishedAt,
                    category = x.Category.CategoryName
                }).FirstOrDefaultAsync();
            if (post == null)
                return NotFound();

            return Json(post);
        }
    }
}
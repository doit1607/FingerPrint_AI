using FinAI.Infrastructure.Data;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class BlogManagementController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly IBlogManagementService _blogManagementService;

        public BlogManagementController(IBlogManagementService blogManagementService, FinAIDbContext context)
        {
            _blogManagementService = blogManagementService;
            _context = context;
        }

        [Route("Blogs")]
        public async Task<IActionResult> Blogs(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All", string sortBy = "Newest")
        {
            var model = await _blogManagementService.GetBlogPostsAsync(
                page: page,
                pageSize: 10,
                searchTerm: searchTerm,
                categoryFilter: categoryFilter,
                statusFilter: statusFilter,
                sortBy: sortBy
            );
            var categories = await _context.BlogCategories.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder)
        .Select(c => new { c.CategoryId, c.CategoryName })
        .ToListAsync();
            ViewBag.Categories = categories;
            return View(model);
        }

        [HttpGet]
        [Route("GetBlogPostCategories")]
        public async Task<IActionResult> GetBlogPostCategories()
        {
            try
            {
                var categories = await _blogManagementService.GetBlogPostCategoriesAsync();
                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("CreateBlogPost")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Json(new { success = false, message = "Không xác định được người dùng đăng nhập" });

            if (Guid.TryParse(userIdClaim.Value, out Guid authorId))
            {
                model.AuthorId = authorId;
            }
            else
            {
                return Json(new { success = false, message = "UserId không hợp lệ" });
            }

            var result = await _blogManagementService.CreateBlogPostAsync(model);
            return Json(new
            {
                success = result,
                message = result ? "Blog post created successfully" : "Failed to create blog post"
            });
        }

        [HttpPost]
        [Route("UpdateBlogPost")]
        public async Task<IActionResult> UpdateBlogPost([FromBody] EditBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.UpdateBlogPostAsync(model);
            return Json(new
            {
                success = result,
                message = result ? "Post updated successfully" : "Failed to update blog post"
            });

        }

        [HttpPost]
        [Route("DeleteBlogPost")]
        public async Task<IActionResult> DeleteBlogPost(Guid id)
        {
            var result = await _blogManagementService.DeleteBlogPostAsync(id);
            return Json(new
            {
                success = result,
                message = result ? "Blog post deleted successfully" : "Failed to delete blog post"
            });
        }

        [HttpPost]
        [Route("ToggleFeatured")]
        public async Task<IActionResult> ToggleFeatured(Guid id)
        {
            var result = await _blogManagementService.ToggleFeaturedAsync(id);
            return Json(new
            {
                success = result,
                message = result ? "Featured status updated" : "Failed to update featured status"
            });
        }

        [HttpPost]
        [Route("PublishBlogPost")]
        public async Task<IActionResult> PublishBlogPost(Guid id)
        {
            var result = await _blogManagementService.PublishBlogPostAsync(id);
            return Json(new
            {
                success = result,
                message = result ? "Blog post published successfully" : "Failed to publish blog post"
            });
        }

        [HttpGet]
        [Route("GetBlogPost/{id}")]
        public async Task<IActionResult> GetBlogPost(Guid id)
        {
            var post = await _blogManagementService.GetBlogPostByIdAsync(id);
            if (post == null)
                return Json(new { success = false, message = "Blog post not found" });

            return Json(new { success = true, data = post });
        }
    }
}

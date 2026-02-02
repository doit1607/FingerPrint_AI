using System;
using System.Threading.Tasks;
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
        public async Task<IActionResult> Blogs(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All", string sortBy = "Latest")
        {
            var model = await _blogManagementService.GetBlogPostsAsync(
                page: page,
                pageSize: 10,
                searchTerm: searchTerm,
                categoryFilter: categoryFilter,
                statusFilter: statusFilter,
                sortBy: sortBy
            );
            var categories = await _context.BlogCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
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

        // Create - accept JSON body for AJAX
        [HttpPost]
        [Route("CreateBlogPost")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostViewModel model)
        {
            if (model == null)
                return Json(new { success = false, message = "Invalid payload" });

            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid authorId))
                return Json(new { success = false, message = "Không xác định được người dùng đăng nhập" });

            model.AuthorId = authorId;

            var result = await _blogManagementService.CreateBlogPostAsync(model);
            return Json(new
            {
                success = result,
                message = result ? "Blog post created successfully" : "Failed to create blog post"
            });
        }

        // Update - accept JSON body for AJAX
        [HttpPost]
        [Route("UpdateBlogPost")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateBlogPost([FromBody] EditBlogPostViewModel model)
        {
            if (model == null)
                return Json(new { success = false, message = "Invalid payload" });

            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.UpdateBlogPostAsync(model);
            return Json(new
            {
                success = result,
                message = result ? "Post updated successfully" : "Failed to update blog post"
            });
        }

        // DELETE: Accept id either in route (/Admin/DeleteBlogPost/{id}) or as JSON body { "id": "..." }
        [HttpPost]
        [Route("DeleteBlogPost/{id?}")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeleteBlogPost([FromRoute] Guid? id, [FromBody] Guid? bodyId)
        {
            try
            {
                var targetId = id ?? bodyId;
                if (targetId == null || targetId == Guid.Empty)
                    return Json(new { success = false, message = "Invalid id" });

                var result = await _blogManagementService.DeleteBlogPostAsync(targetId.Value);
                return Json(new
                {
                    success = result,
                    message = result ? "Blog post deleted successfully" : "Failed to delete blog post"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error deleting blog post: " + ex.Message });
            }
        }

        // Toggle featured (accept JSON body)
        [HttpPost]
        [Route("ToggleFeatured")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ToggleFeatured([FromBody] Guid? id)
        {
            if (id == null || id == Guid.Empty)
                return Json(new { success = false, message = "Invalid id" });

            var result = await _blogManagementService.ToggleFeaturedAsync(id.Value);
            return Json(new
            {
                success = result,
                message = result ? "Featured status updated" : "Failed to update featured status"
            });
        }

        // Publish (accept JSON body)
        [HttpPost]
        [Route("PublishBlogPost")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> PublishBlogPost([FromBody] Guid? id)
        {
            if (id == null || id == Guid.Empty)
                return Json(new { success = false, message = "Invalid id" });

            var result = await _blogManagementService.PublishBlogPostAsync(id.Value);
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
            if (id == Guid.Empty)
                return Json(new { success = false, message = "Invalid id" });
            var post = await _blogManagementService.GetBlogPostByIdAsync(id);
            if (post == null)
                return Json(new { success = false, message = "Blog post not found" });

            return Json(new { success = true, data = post });
        }
    }
}

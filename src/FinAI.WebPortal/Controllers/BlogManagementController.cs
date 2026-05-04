using System;
using System.Linq;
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

        // =====================================================
        // BLOG CATEGORY MANAGEMENT
        // =====================================================

        [HttpGet]
        [Route("GetBlogCategories")]
        public async Task<IActionResult> GetBlogCategories()
        {
            try
            {
                var categories = await _context.BlogCategories
                    .OrderBy(c => c.DisplayOrder)
                    .ThenBy(c => c.CategoryName)
                    .Select(c => new
                    {
                        c.CategoryId,
                        c.CategoryName,
                        c.CategorySlug,
                        c.Description,
                        c.DisplayOrder,
                        c.IsActive,
                        PostCount = c.BlogPosts.Count
                    })
                    .ToListAsync();

                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("CreateBlogCategory")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateBlogCategory([FromBody] BlogCategoryViewModel model)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, message = "Invalid data" });

                if (string.IsNullOrWhiteSpace(model.CategoryName))
                    return Json(new { success = false, message = "Category name is required" });

                // Check if slug already exists
                var slugExists = await _context.BlogCategories
                    .AnyAsync(c => c.CategorySlug == model.CategorySlug);

                if (slugExists)
                    return Json(new { success = false, message = "Slug already exists" });

                var category = new Infrastructure.Models.BlogCategory
                {
                    CategoryId = Guid.NewGuid(),
                    CategoryName = model.CategoryName,
                    CategorySlug = model.CategorySlug,
                    Description = model.Description,
                    DisplayOrder = model.DisplayOrder,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.BlogCategories.Add(category);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Category created successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("UpdateBlogCategory")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateBlogCategory([FromBody] BlogCategoryViewModel model)
        {
            try
            {
                if (model == null || model.CategoryId == Guid.Empty)
                    return Json(new { success = false, message = "Invalid data" });

                var category = await _context.BlogCategories
                    .FindAsync(model.CategoryId);

                if (category == null)
                    return Json(new { success = false, message = "Category not found" });

                // Check if slug already exists (excluding current category)
                var slugExists = await _context.BlogCategories
                    .AnyAsync(c => c.CategorySlug == model.CategorySlug && c.CategoryId != model.CategoryId);

                if (slugExists)
                    return Json(new { success = false, message = "Slug already exists" });

                category.CategoryName = model.CategoryName;
                category.CategorySlug = model.CategorySlug;
                category.Description = model.Description;
                category.DisplayOrder = model.DisplayOrder;
                category.IsActive = model.IsActive;
                category.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Category updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("DeleteBlogCategory/{id}")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeleteBlogCategory(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return Json(new { success = false, message = "Invalid id" });

                var category = await _context.BlogCategories
                    .Include(c => c.BlogPosts)
                    .FirstOrDefaultAsync(c => c.CategoryId == id);

                if (category == null)
                    return Json(new { success = false, message = "Category not found" });

                // Check if category has posts
                if (category.BlogPosts.Any())
                    return Json(new { success = false, message = "Cannot delete category with existing posts" });

                _context.BlogCategories.Remove(category);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Category deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}

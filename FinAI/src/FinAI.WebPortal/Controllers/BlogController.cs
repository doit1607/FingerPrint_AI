using Microsoft.AspNetCore.Mvc;
using FinAI.Services;
using FinAI.ViewModels;

namespace FinAI.WebPortal.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogManagementService _blogService;

        public BlogController(IBlogManagementService blogService)
        {
            _blogService = blogService;
        }

        // ===============================
        // BLOG MANAGEMENT LIST
        // ===============================
        public async Task<IActionResult> Blogs(
            int page = 1,
            string searchTerm = "",
            string categoryFilter = "All",
            string statusFilter = "All",
            string sortBy = "Newest"
        )
        {
            var model = await _blogService.GetBlogPostsAsync(
                page,
                pageSize: 10,
                searchTerm,
                categoryFilter,
                statusFilter,
                sortBy
            );

            return View(model);
        }

        // ===============================
        // CREATE BLOG - GET
        // ===============================
        [HttpGet]
        public IActionResult CreateBlog()
        {
            return View(new CreateBlogPostViewModel());
        }

        // ===============================
        // CREATE BLOG - POST
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBlog(CreateBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _blogService.CreateBlogPostAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Không thể tạo bài viết");
                return View(model);
            }

            return RedirectToAction(nameof(Blogs));
        }

        // ===============================
        // EDIT BLOG - GET
        // ===============================
        [HttpGet]
        public async Task<IActionResult> EditBlog(int id)
        {
            var post = await _blogService.GetBlogPostByIdAsync(id);
            if (post == null)
                return NotFound();

            var model = new EditBlogPostViewModel
            {
                Id = post.Id,
                Title = post.Title,
                Excerpt = post.Excerpt,
                Content = post.Content,
                FeaturedImage = post.FeaturedImage,
                Category = post.Category,
                Tags = post.Tags,
                Status = post.Status,
                IsFeatured = post.IsFeatured
            };

            return View(model);
        }

        // ===============================
        // EDIT BLOG - POST
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBlog(EditBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _blogService.UpdateBlogPostAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Cập nhật bài viết thất bại");
                return View(model);
            }

            return RedirectToAction(nameof(Blogs));
        }

        // ===============================
        // DELETE BLOG
        // ===============================
        [HttpPost]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            await _blogService.DeleteBlogPostAsync(id);
            return RedirectToAction(nameof(Blogs));
        }

        // ===============================
        // TOGGLE FEATURED
        // ===============================
        [HttpPost]
        public async Task<IActionResult> ToggleFeaturedAsync(int id)
        {
            await _blogService.ToggleFeaturedAsync(id);
            return RedirectToAction(nameof(Blogs));
        }

        // ===============================
        // PUBLISH BLOG
        // ===============================
        [HttpPost]
        public async Task<IActionResult> PublishBlog(int id)
        {
            await _blogService.PublishBlogPostAsync(id);
            return RedirectToAction(nameof(Blogs));
        }
    }
}

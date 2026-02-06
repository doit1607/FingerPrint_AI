using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class SubscriptionManagementController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<SubscriptionManagementController> _logger;
        public SubscriptionManagementController(FinAIDbContext context, ILogger<SubscriptionManagementController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Route("Subscriptions")]
        public IActionResult Subscriptions(int page = 1, string searchTerm = "", string statusFilter = "All", string serviceFilter = "All")
        {
            return View();
        }

        [HttpGet]
        [Route("GetAllSubscriptions")]
        public async Task<IActionResult> GetAllSubscriptions(int page = 1, int pageSize = 20,
            string searchTerm = "", string statusFilter = "All", string serviceFilter = "All")
        {
            try
            {
                var query = _context.UserSubscriptions
                    .Include(s => s.User)
                    .Include(s => s.Service)
                    .Include(s => s.Payments)
                    .AsQueryable();

                // Search filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(s =>
                        (s.User.FirstName + " " + s.User.LastName).Contains(searchTerm) ||
                        s.User.Email.Contains(searchTerm) ||
                        s.Service.ServiceName.Contains(searchTerm));
                }

                // Status filter
                if (statusFilter != "All")
                {
                    query = query.Where(s => s.Status == statusFilter);
                }

                // Service filter
                if (serviceFilter != "All" && Guid.TryParse(serviceFilter, out Guid serviceId))
                {
                    query = query.Where(s => s.ServiceId == serviceId);
                }

                var totalCount = await query.CountAsync();
                var subscriptions = await query
                    .OrderByDescending(s => s.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new
                    {
                        s.SubscriptionId,
                        s.UserId,
                        UserName = s.User.FirstName + " " + s.User.LastName,
                        UserEmail = s.User.Email,
                        s.ServiceId,
                        ServiceName = s.Service.ServiceName,
                        s.Status,
                        s.SubscribedAt,
                        s.ExpiresAt,
                        s.CancelledAt,
                        s.PaidAmount,
                        s.PaymentMethod,
                        s.PaymentTransactionId,
                        s.AutoRenew,
                        s.CreatedAt,
                        s.UpdatedAt,
                        TotalPayments = s.Payments.Count,
                        LastPaymentDate = s.Payments.OrderByDescending(p => p.CreatedAt).FirstOrDefault() != null 
                            ? (DateTime?)s.Payments.OrderByDescending(p => p.CreatedAt).FirstOrDefault().CreatedAt 
                            : null
                    })
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = subscriptions,
                    totalCount,
                    currentPage = page,
                    pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subscriptions");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("GetAllPayments")]
        public async Task<IActionResult> GetAllPayments(int page = 1, int pageSize = 20,
            string searchTerm = "", string statusFilter = "All", string methodFilter = "All")
        {
            try
            {
                var query = _context.Payments
                    .Include(p => p.User)
                    .Include(p => p.Subscription)
                        .ThenInclude(s => s.Service)
                    .AsQueryable();

                // Search filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(p =>
                        (p.User.FirstName + " " + p.User.LastName).Contains(searchTerm) ||
                        p.User.Email.Contains(searchTerm) ||
                        p.TransactionId.Contains(searchTerm));
                }

                // Status filter
                if (statusFilter != "All")
                {
                    query = query.Where(p => p.Status == statusFilter);
                }

                // Payment method filter
                if (methodFilter != "All")
                {
                    query = query.Where(p => p.PaymentMethod == methodFilter);
                }

                var totalCount = await query.CountAsync();
                var payments = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new
                    {
                        p.PaymentId,
                        p.UserId,
                        UserName = p.User.FirstName + " " + p.User.LastName,
                        UserEmail = p.User.Email,
                        p.SubscriptionId,
                        ServiceName = p.Subscription != null ? p.Subscription.Service.ServiceName : "N/A",
                        p.Amount,
                        p.Currency,
                        p.PaymentMethod,
                        p.Status,
                        p.TransactionId,
                        p.PaymentGateway,
                        p.CreatedAt,
                        p.CompletedAt,
                        p.FailureReason,
                        p.Notes
                    })
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = payments,
                    totalCount,
                    currentPage = page,
                    pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payments");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("GetSubscriptionStats")]
        public async Task<IActionResult> GetSubscriptionStats()
        {
            try
            {
                var totalSubscriptions = await _context.UserSubscriptions.CountAsync();
                var activeSubscriptions = await _context.UserSubscriptions.CountAsync(s => s.Status == "Active");
                var expiredSubscriptions = await _context.UserSubscriptions.CountAsync(s => s.Status == "Expired");
                var cancelledSubscriptions = await _context.UserSubscriptions.CountAsync(s => s.Status == "Cancelled");

                var totalRevenue = await _context.Payments
                    .Where(p => p.Status == "Completed")
                    .SumAsync(p => p.Amount);

                var monthlyRevenue = await _context.Payments
                    .Where(p => p.Status == "Completed" && p.CreatedAt.Month == DateTime.UtcNow.Month)
                    .SumAsync(p => p.Amount);

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalSubscriptions,
                        activeSubscriptions,
                        expiredSubscriptions,
                        cancelledSubscriptions,
                        totalRevenue,
                        monthlyRevenue
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subscription stats");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("GetServicesForFilter")]
        public async Task<IActionResult> GetServicesForFilter()
        {
            try
            {
                var services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .Select(s => new
                    {
                        s.ServiceId,
                        s.ServiceName
                    })
                    .ToListAsync();

                return Json(new { success = true, data = services });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting services");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("UpdateSubscriptionStatus")]
        public async Task<IActionResult> UpdateSubscriptionStatus([FromBody] UpdateSubscriptionStatusDto model)
        {
            try
            {
                var subscription = await _context.UserSubscriptions
                    .FirstOrDefaultAsync(s => s.SubscriptionId == model.SubscriptionId);
                    
                if (subscription == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy subscription" });
                }

                var oldStatus = subscription.Status;
                subscription.Status = model.NewStatus;
                subscription.UpdatedAt = DateTime.UtcNow;

                if (model.NewStatus == "Cancelled")
                {
                    subscription.CancelledAt = DateTime.UtcNow;
                }

                // Get current user ID and validate it exists
                Guid? performedByUserId = null;
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid userId))
                {
                    // Verify user exists in database
                    var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);
                    if (userExists)
                    {
                        performedByUserId = userId;
                    }
                }

                string action = model.NewStatus switch
                {
                    "Active" => "Activated",
                    "Cancelled" => "Cancelled",
                    "Expired" => "Expired",
                    _ => "Activated" // Default fallback
                };

                // Create history record
                var history = new SubscriptionHistory
                {
                    HistoryId = Guid.NewGuid(),
                    SubscriptionId = subscription.SubscriptionId,
                    Action = action,
                    OldStatus = oldStatus,
                    NewStatus = model.NewStatus,
                    Reason = model.Reason,
                    CreatedAt = DateTime.UtcNow,
                    PerformedByUserId = performedByUserId
                };

                _context.SubscriptionHistories.Add(history);
                
                // Save changes
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error updating subscription status");
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                return Json(new { success = false, message = $"Lỗi database: {innerMessage}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating subscription status");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("GetSubscriptionDetail/{id}")]
        public async Task<IActionResult> GetSubscriptionDetail(Guid id)
        {
            try
            {
                var subscription = await _context.UserSubscriptions
                    .Include(s => s.User)
                    .Include(s => s.Service)
                    .Include(s => s.Payments)
                    .Include(s => s.SubscriptionHistories)
                        .ThenInclude(h => h.PerformedByUser)
                    .FirstOrDefaultAsync(s => s.SubscriptionId == id);

                if (subscription == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy subscription" });
                }

                var result = new
                {
                    subscription.SubscriptionId,
                    subscription.UserId,
                    UserName = subscription.User.FirstName + " " + subscription.User.LastName,
                    UserEmail = subscription.User.Email,
                    subscription.ServiceId,
                    ServiceName = subscription.Service.ServiceName,
                    subscription.Status,
                    subscription.SubscribedAt,
                    subscription.ExpiresAt,
                    subscription.CancelledAt,
                    subscription.PaidAmount,
                    subscription.PaymentMethod,
                    subscription.PaymentTransactionId,
                    subscription.AutoRenew,
                    subscription.CreatedAt,
                    subscription.UpdatedAt,
                    Payments = subscription.Payments.Select(p => new
                    {
                        p.PaymentId,
                        p.Amount,
                        p.Currency,
                        p.PaymentMethod,
                        p.Status,
                        p.TransactionId,
                        p.CreatedAt,
                        p.CompletedAt
                    }).ToList(),
                    History = subscription.SubscriptionHistories.Select(h => new
                    {
                        h.HistoryId,
                        h.Action,
                        h.OldStatus,
                        h.NewStatus,
                        h.Reason,
                        h.CreatedAt,
                        PerformedBy = h.PerformedByUser != null ? h.PerformedByUser.FirstName + " " + h.PerformedByUser.LastName : "System"
                    }).OrderByDescending(h => h.CreatedAt).ToList()
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subscription detail");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("GetPaymentDetail/{id}")]
        public async Task<IActionResult> GetPaymentDetail(Guid id)
        {
            try
            {
                var payment = await _context.Payments
                    .Include(p => p.User)
                    .Include(p => p.Subscription)
                        .ThenInclude(s => s.Service)
                    .FirstOrDefaultAsync(p => p.PaymentId == id);

                if (payment == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy payment" });
                }

                var result = new
                {
                    payment.PaymentId,
                    payment.UserId,
                    UserName = payment.User.FirstName + " " + payment.User.LastName,
                    UserEmail = payment.User.Email,
                    payment.SubscriptionId,
                    ServiceName = payment.Subscription?.Service?.ServiceName,
                    payment.Amount,
                    payment.Currency,
                    payment.PaymentMethod,
                    payment.Status,
                    payment.TransactionId,
                    payment.PaymentGateway,
                    payment.CreatedAt,
                    payment.CompletedAt,
                    payment.FailureReason,
                    payment.Notes
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment detail");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("DeleteSubscription/{id}")]
        public async Task<IActionResult> DeleteSubscription(Guid id)
        {
            try
            {
                var subscription = await _context.UserSubscriptions
                    .Include(s => s.Payments)
                    .Include(s => s.SubscriptionHistories)
                    .FirstOrDefaultAsync(s => s.SubscriptionId == id);

                if (subscription == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy subscription" });
                }

                // Delete related records first (due to foreign key constraints)
                
                // 1. Delete subscription histories
                if (subscription.SubscriptionHistories.Any())
                {
                    _context.SubscriptionHistories.RemoveRange(subscription.SubscriptionHistories);
                }

                // 2. Delete related payments
                if (subscription.Payments.Any())
                {
                    _context.Payments.RemoveRange(subscription.Payments);
                }

                // 3. Delete the subscription itself
                _context.UserSubscriptions.Remove(subscription);

                // Save all changes
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Subscription {id} deleted permanently by admin");

                return Json(new 
                { 
                    success = true, 
                    message = "Subscription đã được xóa vĩnh viễn khỏi hệ thống!" 
                });
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, $"Database error deleting subscription {id}");
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                return Json(new 
                { 
                    success = false, 
                    message = $"Lỗi database khi xóa: {innerMessage}" 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting subscription {id}");
                return Json(new 
                { 
                    success = false, 
                    message = $"Lỗi khi xóa subscription: {ex.Message}" 
                });
            }
        }
    }
    public class UpdateSubscriptionStatusDto
    {
        public Guid SubscriptionId { get; set; }
        public string NewStatus { get; set; } = null!;
        public string? Reason { get; set; }
    }
}

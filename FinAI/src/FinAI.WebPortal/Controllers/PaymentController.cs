using System.Security.Claims;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    [Authorize]

    public class PaymentController : Controller
    {
        private readonly FinAIDbContext _context;

        public PaymentController(FinAIDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index(int serviceId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null || !service.IsActive)
            {
                return RedirectToAction("Index", "Service");
            }
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await _context.Users.FindAsync(userId);
            var viewModel = new PaymentViewModel
            {
                Service = service,
                CurrentUser = user
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Process([FromBody] ProcessPaymentRequest request)
        {
            if (!ModelState.IsValid) return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var service = await _context.Services.FindAsync(request.ServiceId);

                if (service == null) return Json(new { success = false, message = "Dịch vụ không tồn tại" });


                var subscription = new UserSubscription
                {
                    UserId = userId,
                    ServiceId = service.ServiceId,
                    SubscribedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(service.DurationDay ?? 30),
                    Status = "Pending",
                    PaidAmount = 0,
                    AutoRenew = false,
                    PaymentMethod = request.PaymentMethod,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.UserSubscriptions.Add(subscription);
                await _context.SaveChangesAsync();

                var payment = new Payment
                {
                    UserId = userId,
                    SubscriptionId = subscription.SubscriptionId,
                    Amount = service.Price,
                    Currency = service.Currency,
                    PaymentMethod = request.PaymentMethod,
                    Status = "Pending",
                    PaymentGateway = "System",
                    CreatedAt = DateTime.UtcNow,
                    Notes = $"Mã GD: {request.TransactionCode}. {request.Notes}",
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                var history = new SubscriptionHistory
                {
                    SubscriptionId = subscription.SubscriptionId,
                    Action = "Create",
                    OldStatus = null,
                    NewStatus = "Pending",
                    Reason = $"Đăng ký dịch vụ: {service.ServiceName}",
                    CreatedAt = DateTime.UtcNow,
                    PerformedByUserId = userId
                };
                _context.SubscriptionHistories.Add(history);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Json(new { success = true, message = "Đơn hàng đã được tạo thành công!", paymentId = payment.PaymentId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckStatus(int paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return Json(new { status = "Error" });
            return Json(new { status = payment.Status });
        }

        public IActionResult Success(int id)
        {
            return View();
        }
    }
}

using System.Security.Claims;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // 1. Kiểm tra Dịch vụ
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null || !service.IsActive) return RedirectToAction("Index", "Service");

            var user = await _context.Users.FindAsync(userId);

            // 2. CHECK IDEMPOTENCY (Chống Spam)
            var existingPayment = await _context.Payments
                .Include(p => p.Subscription)
                .Where(p => p.UserId == userId
                         && p.Subscription.ServiceId == serviceId
                         && p.Status == "Pending")
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();

            Payment paymentData;
            string transactionCode;

            if (existingPayment != null)
            {
                // A. Đơn cũ -> Dùng lại
                paymentData = existingPayment;

                // SỬA Ở ĐÂY: Lấy trực tiếp từ cột TransactionId (nếu null thì fallback)
                transactionCode = existingPayment.TransactionId ?? "UNKNOWN";
            }
            else
            {
                // B. Đơn mới -> Tạo mã mới
                transactionCode = "HF" + new Random().Next(100000, 999999);

                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Tạo Subscription
                    var subscription = new UserSubscription
                    {
                        UserId = userId,
                        ServiceId = service.ServiceId,
                        SubscribedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddDays(service.DurationDay ?? 30),
                        Status = "Pending",
                        PaidAmount = 0,
                        PaymentMethod = "bank",

                        // SỬA Ở ĐÂY: Lưu luôn mã giao dịch vào bảng Subscription cho dễ tra cứu
                        PaymentTransactionId = transactionCode,

                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _context.UserSubscriptions.Add(subscription);
                    await _context.SaveChangesAsync();

                    // Tạo Payment
                    paymentData = new Payment
                    {
                        UserId = userId,
                        SubscriptionId = subscription.SubscriptionId,
                        Amount = service.Price,
                        Currency = service.Currency,
                        PaymentMethod = "bank",
                        Status = "Pending",
                        PaymentGateway = "System",
                        CreatedAt = DateTime.UtcNow,
                        TransactionId = transactionCode,
                        Notes = $"Khởi tạo thanh toán cho dịch vụ {service.ServiceName}"
                    };
                    _context.Payments.Add(paymentData);
                    await _context.SaveChangesAsync();

                    // Lưu lịch sử
                    var history = new SubscriptionHistory
                    {
                        SubscriptionId = subscription.SubscriptionId,
                        Action = "Created",
                        NewStatus = "Pending",
                        Reason = $"Khởi tạo đơn hàng: {service.ServiceName}",
                        CreatedAt = DateTime.UtcNow,
                        PerformedByUserId = userId
                    };
                    _context.SubscriptionHistories.Add(history);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    return RedirectToAction("Error", "Home");
                }
            }

            var viewModel = new PaymentViewModel
            {
                Service = service,
                CurrentUser = user,
                PaymentId = paymentData.PaymentId,
                TransactionId = transactionCode,

                Amount = paymentData.Amount
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> CheckStatus(int paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return Json(new { status = "Error" });

            return Json(new { status = payment.Status });
        }

        public async Task<IActionResult> Success(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Subscription)
                .ThenInclude(s => s.Service)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(payment);
        }
    }
}

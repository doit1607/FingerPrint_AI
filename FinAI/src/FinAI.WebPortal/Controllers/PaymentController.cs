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
        public async Task<IActionResult> Index(Guid serviceId)
        {
            // 🔴 Cũ: int.Parse(...)
            // 🟢 Mới: Guid.Parse(...)
            // Kiểm tra null an toàn hơn
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // 1. Kiểm tra Dịch vụ
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null || !service.IsActive) return RedirectToAction("Index", "Service");

            var user = await _context.Users.FindAsync(userId);

            // ✅ KIỂM TRA XEM NGƯỜI DÙNG ĐÃ CÓ GÓI ĐANG HOẠT ĐỘNG CHƯA
            var activeSubscription = await _context.UserSubscriptions
                .Where(s => s.UserId == userId 
                         && s.ServiceId == serviceId 
                         && s.Status == "Active" 
                         && s.ExpiresAt.HasValue 
                         && s.ExpiresAt.Value > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (activeSubscription != null)
            {
                TempData["Warning"] = $"Bạn đang sử dụng gói {service.ServiceName}. Gói sẽ hết hạn vào {activeSubscription.ExpiresAt.Value.ToString("dd/MM/yyyy")}. Vui lòng đợi hết hạn hoặc liên hệ admin để gia hạn.";
                return RedirectToAction("Index", "Profile");
            }

            // 2. CHECK IDEMPOTENCY (Chống Spam)
            var existingPayment = await _context.Payments
                .Include(p => p.Subscription)
                .Where(p => p.UserId == userId
                         && p.Subscription != null
                         && p.Subscription.ServiceId == serviceId
                         && p.Status == "Pending")
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();

            Payment paymentData;
            string transactionCode;

            if (existingPayment != null)
            {
                paymentData = existingPayment;
                transactionCode = existingPayment.TransactionId ?? "UNKNOWN";
            }
            else
            {
                transactionCode = "HF" + new Random().Next(100000, 999999);

                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var subscription = new UserSubscription
                    {
                        UserId = userId,
                        ServiceId = service.ServiceId,
                        SubscribedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddDays(service.DurationDay ?? 30),
                        Status = "Pending",
                        PaidAmount = 0,
                        PaymentMethod = "bank",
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
                        SubscriptionId = subscription.SubscriptionId, // Guid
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
                        SubscriptionId = subscription.SubscriptionId, // Guid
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
                PaymentId = paymentData.PaymentId, // Guid
                TransactionId = transactionCode,
                Amount = paymentData.Amount
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> CheckStatus(Guid paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return Json(new { status = "Error" });

            return Json(new { status = payment.Status });
        }

        public async Task<IActionResult> Success(Guid id)
        {
            var payment = await _context.Payments
                .Include(p => p.Subscription)
                .ThenInclude(s => s.Service)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin thanh toán";
                return RedirectToAction("Index", "Home");
            }

            // Hiển thị thông báo thành công và redirect về Profile
            TempData["Success"] = $"Thanh toán thành công! Bạn đã đăng ký gói {payment.Subscription?.Service?.ServiceName}. Mã giao dịch: {payment.TransactionId}";
            return RedirectToAction("Index", "Profile");
        }
    }
}

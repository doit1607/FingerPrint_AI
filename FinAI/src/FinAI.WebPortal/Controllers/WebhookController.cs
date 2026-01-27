using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace FinAI.WebPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<WebhookController> _logger;
        private readonly IConfiguration _configuration;

        public WebhookController(FinAIDbContext context, ILogger<WebhookController> logger, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        [HttpPost("sepay")]
        public async Task<IActionResult> HandleSePayWebhook([FromBody] SePayWebhookData data)
        {
            try
            {
                // ==================== 1. CHECK BẢO MẬT ====================
                // Lấy token chuẩn từ file cấu hình
                string configSecret = _configuration["SePay:ApiSecret"];
                string receivedHeader = Request.Headers["Authorization"].FirstOrDefault();

                // Kiểm tra xem có cấu hình chưa, nếu chưa thì log warning
                if (string.IsNullOrEmpty(configSecret))
                {
                    _logger.LogError("Webhook Error: Chưa cấu hình SePay:ApiSecret trong appsettings.json");
                    return StatusCode(500);
                }

                // So sánh token (Dùng so sánh chuỗi chính xác để an toàn hơn Contains)
                if (string.IsNullOrEmpty(receivedHeader) || receivedHeader != configSecret)
                {
                    _logger.LogWarning($"Webhook: Sai Token! Nhận được: '{receivedHeader}'");
                    return Unauthorized(new { message = "Invalid Authorization Token" });
                }

                _logger.LogInformation($"Nhận Webhook: {data.content} - Số tiền: {data.transferAmount}");

                // ==================== 2. TÌM MÃ GIAO DỊCH ====================
                // Regex tìm chuỗi bắt đầu bằng HF và theo sau là 6 số
                var match = Regex.Match(data.content, @"HF\d{6}", RegexOptions.IgnoreCase);

                if (!match.Success)
                {
                    // Trả về success=true để SePay không gửi lại nữa (vì đơn này sai cú pháp, gửi lại cũng vô ích)
                    return Ok(new { success = true, message = "Không tìm thấy mã đơn hàng HF..." });
                }

                string transactionCode = match.Value.ToUpper(); // Ví dụ: HF123456

                // ==================== 3. TÌM ĐƠN HÀNG TRONG DB ====================
                var payment = await _context.Payments
                    .Include(p => p.Subscription)
                    .FirstOrDefaultAsync(p => p.TransactionId == transactionCode && p.Status == "Pending");

                if (payment == null)
                {
                    _logger.LogInformation($"Đơn {transactionCode} không tồn tại hoặc đã xong.");
                    return Ok(new { success = true, message = "Đơn hàng không tồn tại hoặc đã xử lý." });
                }

                // ==================== 4. KIỂM TRA SỐ TIỀN ====================
                // Cho phép sai số nhỏ (ví dụ khách chuyển dư 100đ vẫn nhận), hoặc bắt buộc >=
                if (data.transferAmount < payment.Amount)
                {
                    _logger.LogWarning($"Đơn {transactionCode}: Thiếu tiền. Cần {payment.Amount}, Nhận {data.transferAmount}");
                    // Có thể return false để SePay gửi lại sau, hoặc xử lý thủ công
                    return Ok(new { success = false, message = "Số tiền không đủ." });
                }

                // ==================== 5. KÍCH HOẠT DỊCH VỤ ====================
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // A. Cập nhật Payment
                    payment.Status = "Completed";
                    payment.CompletedAt = DateTime.UtcNow;
                    payment.PaymentGateway = "SePay"; // Hoặc "VietQR"
                    payment.Notes = (payment.Notes ?? "") + $" | Webhook nhận {data.transferAmount:N0} lúc {DateTime.Now:HH:mm}";

                    // B. Cập nhật Subscription
                    if (payment.Subscription != null)
                    {
                        payment.Subscription.Status = "Active";
                        payment.Subscription.PaidAmount = data.transferAmount;
                        // payment.Subscription.PaymentTransactionId = data.referenceCode; // Lưu mã tham chiếu ngân hàng nếu muốn
                    }

                    // C. Lưu lịch sử
                    // LƯU Ý: Chỗ này 'Action' phải khớp với Check Constraint trong DB của bạn
                    // Nếu DB chỉ cho 'Subscribed', 'Renewed'... thì hãy chọn từ đó.
                    // Nếu DB cho phép 'Activated' thì dùng 'Activated'.
                    var history = new SubscriptionHistory
                    {
                        SubscriptionId = payment.SubscriptionId ?? 0,
                        Action = "Activated", // <-- KIỂM TRA LẠI DATABASE XEM TỪ NÀY CÓ ĐƯỢC PHÉP KHÔNG
                        OldStatus = "Pending",
                        NewStatus = "Active",
                        Reason = $"Tự động kích hoạt qua Webhook (Nhận {data.transferAmount:N0})",
                        CreatedAt = DateTime.UtcNow,
                        PerformedByUserId = null
                    };
                    _context.SubscriptionHistories.Add(history);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    _logger.LogInformation($"✅ KÍCH HOẠT THÀNH CÔNG ĐƠN: {transactionCode}");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Lỗi Database khi xử lý Webhook");
                    throw; // Ném lỗi để SePay biết mà gửi lại (Retry)
                }

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Webhook Crashed");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }
    }

    // Class hứng dữ liệu (DTO) chuẩn theo Payload thực tế của SePay
    public class SePayWebhookData
    {
        public long id { get; set; }
        public string gateway { get; set; }
        public string transactionDate { get; set; }
        public string accountNumber { get; set; }

        public string? subAccount { get; set; }
        public string? code { get; set; }

        public decimal transferAmount { get; set; }
        public string transferType { get; set; }
        public string content { get; set; }
        public string referenceCode { get; set; }
        public string description { get; set; }

        public decimal? accumulated { get; set; }
    }
}
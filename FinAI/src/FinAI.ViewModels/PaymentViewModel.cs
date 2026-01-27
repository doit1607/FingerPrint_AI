using FinAI.Infrastructure.Models;

namespace FinAI.ViewModels
{
    public class PaymentViewModel
    {
        public Service Service { get; set; } = null!;
        public User? CurrentUser { get; set; }
        public Guid PaymentId { get; set; }
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
    }

    public class ProcessPaymentRequest
    {
        public Guid ServiceId { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PaymentMethod { get; set; } = null!; 
        public string? Notes { get; set; }
        public string? PromoCode { get; set; }
        public string? TransactionId { get; set; }
    }
}
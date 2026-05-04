using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinAI.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Stats
        public int TotalUsers { get; set; }
        public int ActiveSubscriptions { get; set; }
        public int TotalChatSessions { get; set; }
        public decimal TotalRevenue { get; set; }

        // Lists
        public List<RecentUserVm> RecentUsers { get; set; } = new();
        public List<RecentTransactionVm> RecentTransactions { get; set; } = new();

        // Charts
        public List<string> RevenueLabels { get; set; } = new();
        public List<decimal> RevenueData { get; set; } = new();

        public List<string> ActivityLabels { get; set; } = new();
        public List<int> ActivityData { get; set; } = new();
    }

    public class RecentUserVm
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class RecentTransactionVm
    {
        public string Id { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Plan { get; set; } = "";
        public decimal Amount { get; set; }
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}

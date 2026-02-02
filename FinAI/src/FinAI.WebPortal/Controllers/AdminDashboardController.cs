using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly FinAIDbContext _context;

        public AdminDashboardController(FinAIDbContext context)
        {
            _context = context;
        }

        [Route("Dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel();

            // Stats
            model.TotalUsers = await _context.Users.CountAsync();

            // Active subscriptions (assume UserSubscriptions has Status)
            model.ActiveSubscriptions = await _context.UserSubscriptions
                .CountAsync(us => us.Status != null && us.Status.ToLower() == "active");

            // Total chat sessions: distinct guest sessions + distinct user conversations
            var guestSessions = await _context.Messages
                .Where(m => !string.IsNullOrEmpty(m.GuestSessionId))
                .Select(m => m.GuestSessionId)
                .Distinct()
                .CountAsync();

            var userConversations = await _context.Messages
                .Where(m => m.SenderId != null || m.ReceiverId != null)
                .Select(m => m.SenderId != null ? m.SenderId : m.ReceiverId)
                .Distinct()
                .CountAsync();

            model.TotalChatSessions = guestSessions + userConversations;

            // Total revenue (successful/completed payments)
            model.TotalRevenue = await _context.Payments
                .Where(p => p != null && (p.Status == null || p.Status.ToLower() == "completed" || p.Status.ToLower() == "success"))
                .Select(p => (decimal?)p.Amount)
                .SumAsync() ?? 0m;

            // Recent users
            model.RecentUsers = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Take(6)
                .Select(u => new RecentUserVm
                {
                    FullName = (u.FirstName ?? "") + " " + (u.LastName ?? ""),
                    Email = u.Email,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            // Recent transactions
            model.RecentTransactions = await _context.Payments
                .OrderByDescending(p => p.CreatedAt)
                .Take(8)
                .Select(p => new RecentTransactionVm
                {
                    Id = p.PaymentId.ToString(),
                    UserName = p.User != null ? (p.User.FirstName + " " + p.User.LastName) : (p.UserId != Guid.Empty ? p.UserId.ToString() : "Unknown"),
                    Plan = p.PaymentMethod ?? "N/A",
                    Amount = p.Amount,
                    Status = p.Status ?? "Unknown",
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            // Revenue chart - last 6 months
            var now = DateTime.UtcNow;
            var startMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-5);
            var revenueGroups = await _context.Payments
    .Where(p => p.CreatedAt >= startMonth && p.Status == "Completed")
    .GroupBy(p => new { p.CreatedAt.Year, p.CreatedAt.Month })
    .OrderBy(g => g.Key.Year)
    .ThenBy(g => g.Key.Month)
    .Select(g => new
    {
        Label = $"{g.Key.Month:00}/{g.Key.Year}",
        Total = g.Sum(x => x.Amount)
    })
    .ToListAsync();

            // Ensure labels cover each month
            model.RevenueLabels.Clear();
            model.RevenueData.Clear();
            for (int i = 0; i < 6; i++)
            {
                var dt = startMonth.AddMonths(i);
                var label = $"{dt.Month:00}/{dt.Year}";
                model.RevenueLabels.Add(label);
                var grp = revenueGroups.FirstOrDefault(g => g.Label == label);
                model.RevenueData.Add(grp?.Total ?? 0m);
            }

            // Activity chart - messages per day last 7 days
            var startDay = now.Date.AddDays(-6);
            var messages = await _context.Messages
    .Where(m => m.CreatedAt >= startDay)
    .GroupBy(m => m.CreatedAt.Date)
    .Select(g => new
    {
        Day = g.Key,
        Count = g.Count()
    })
    .OrderBy(x => x.Day)
    .ToListAsync();

            model.ActivityLabels.Clear();
            model.ActivityData.Clear();
            for (int i = 0; i < 7; i++)
            {
                var day = startDay.AddDays(i);
                model.ActivityLabels.Add(day.ToString("dd/MM"));
                var entry = messages.FirstOrDefault(m => m.Day == day);
                model.ActivityData.Add(entry?.Count ?? 0);
            }

            return View(model);
        }
    }
}


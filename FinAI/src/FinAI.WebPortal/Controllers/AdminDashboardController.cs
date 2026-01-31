using System.Globalization;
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
        private readonly IUserManagementService _userManagementService;
        private readonly IServiceManagementService _serviceManagementService;
        private readonly IBlogManagementService _blogManagementService;
        private readonly ITestManagementService _testManagementService;
        private readonly IQuestionManagementService _questionManagementService;
        private readonly IPersonalityTypeService _personalityTypeService;

        private readonly ILogger<AdminDashboardController> _logger;
        private readonly FinAIDbContext _context;

        public AdminDashboardController(
            IUserManagementService userManagementService,
            IServiceManagementService serviceManagementService,
            IBlogManagementService blogManagementService,
            ITestManagementService testManagementService,
            IQuestionManagementService questionManagementService,
            IPersonalityTypeService personalityTypeService,
            ILogger<AdminDashboardController> logger,
            FinAIDbContext context)
        {
            _userManagementService = userManagementService;
            _serviceManagementService = serviceManagementService;
            _blogManagementService = blogManagementService;
            _testManagementService = testManagementService;
            _questionManagementService = questionManagementService;
            _personalityTypeService = personalityTypeService;
            _context = context;
            _logger = logger;
        }

        [Route("Dashboard")]
        public IActionResult Dashboard()
        {
            return View();
        }

    }
}


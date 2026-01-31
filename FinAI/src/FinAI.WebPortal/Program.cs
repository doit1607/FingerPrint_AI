using FinAI.Infrastructure.Data;
using FinAI.ViewModels;
using FinAI.WebPortal.Middleware;
using FinAI.WebPortal.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using FinAI.Services;
using System.Text;
using FinAI.WebPortal.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using FinAI.Infrastructure.Models;

namespace FinAI.WebPortal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add DbContext
            builder.Services.AddDbContext<FinAIDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn")));

            Console.WriteLine(
    builder.Configuration.GetConnectionString("MyCnn")
);
            // Configure JWT Settings
            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection("JwtSettings"));

            var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

            // Add JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings!.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                    ClockSkew = TimeSpan.Zero
                };

                // Read token from cookie instead of Authorization header
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // Try to get token from cookie first
                        context.Token = context.Request.Cookies["AccessToken"];

                        // If not in cookie, try Authorization header
                        if (string.IsNullOrEmpty(context.Token))
                        {
                            var authorization = context.Request.Headers["Authorization"].ToString();
                            if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer "))
                            {
                                context.Token = authorization.Substring("Bearer ".Length).Trim();
                            }
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            builder.Services.AddAuthorization();

            // Register Services
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<IUserManagementService, UserManagementService>();
            builder.Services.AddScoped<IServiceManagementService, ServiceManagementService>();
            builder.Services.AddScoped<IBlogManagementService, BlogManagementService>();
            builder.Services.AddScoped<ITestService, TestService>();
            builder.Services.AddScoped<ITestManagementService, TestManagementService>();
            builder.Services.AddScoped<IPersonalityTypeService, PersonalityTypeService>();
            builder.Services.AddScoped<IQuestionManagementService, QuestionManagementService>();
            builder.Services.AddScoped<IMessageService, MessageService>();
            builder.Services.AddHttpClient<IAIService, GeminiService>();
            builder.Services.AddScoped<IEmailService, EmailService>();

            // Add HttpClient for calling Backend API
            builder.Services.AddHttpClient();

            // Add HttpContextAccessor
            builder.Services.AddHttpContextAccessor();

            // Add SignalR
            builder.Services.AddSignalR();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                // Add no-cache headers for development
                app.Use(async (context, next) =>
                {
                    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                    context.Response.Headers["Pragma"] = "no-cache";
                    context.Response.Headers["Expires"] = "0";
                    await next();
                });
            }
            

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseJwtRefresh();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapHub<ChatHub>("/chathub");

            // --- Seed default admin from configuration (development convenience) ---
            // This will create the Role (if missing) and Admin user (if missing).
            // WARNING: storing passwords in appsettings is insecure for production.
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var config = services.GetRequiredService<IConfiguration>();
                    var db = services.GetRequiredService<FinAIDbContext>();

                    var adminSection = config.GetSection("DefaultAdmin");
                    var adminEmail = adminSection.GetValue<string>("Email");
                    var adminPassword = adminSection.GetValue<string>("Password");
                    var adminFirst = adminSection.GetValue<string>("FirstName") ?? "System";
                    var adminLast = adminSection.GetValue<string>("LastName") ?? "Admin";
                    var adminPhone = adminSection.GetValue<string>("PhoneNumber") ?? "";
                    var adminRoleName = adminSection.GetValue<string>("RoleName") ?? "Admin";

                    if (!string.IsNullOrEmpty(adminEmail) && !string.IsNullOrEmpty(adminPassword))
                    {
                        // Ensure role exists
                        var role = db.Roles.FirstOrDefault(r => r.RoleName == adminRoleName);
                        if (role == null)
                        {
                            role = new Role
                            {
                                RoleName = adminRoleName,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };
                            db.Roles.Add(role);
                            db.SaveChanges();
                        }

                        // Ensure user does not already exist
                        var existing = db.Users.FirstOrDefault(u => u.Email == adminEmail);
                        if (existing == null)
                        {
                            var hasher = new PasswordHasher<User>();
                            var newUser = new User
                            {
                                Email = adminEmail,
                                FirstName = adminFirst,
                                LastName = adminLast,
                                PhoneNumber = adminPhone,
                                Gender = null,
                                DateOfBirth = null,
                                RoleId = role.RoleId,
                                IsActive = true,
                                EmailConfirmed = true,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };
                            newUser.PasswordHash = hasher.HashPassword(newUser, adminPassword);

                            db.Users.Add(newUser);
                            db.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Do not crash startup for seed errors; log to console
                    Console.WriteLine($"Admin seeding error: {ex.Message}");
                }
            }
            // --- end seed ---

            app.Run();
        }
    }
}

using FinAI.BackendServer.Services;

namespace FinAI.BackendServer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllers();
            
            // Configure CORS để WebPortal có thể gọi API
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowWebPortal", policy =>
                {
                    policy.WithOrigins("https://localhost:7001", "http://localhost:5001") // WebPortal URLs
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            // Register GeminiService
            builder.Services.AddHttpClient<GeminiService>();
            builder.Services.AddScoped<GeminiService>();

            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() 
                { 
                    Title = "FinAI Backend API", 
                    Version = "v1",
                    Description = "API for Hi!Five Fingerprint Analysis System"
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            
            // Enable CORS
            app.UseCors("AllowWebPortal");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

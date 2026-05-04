using Microsoft.AspNetCore.Http;
using FinAI.Services;
using System.IdentityModel.Tokens.Jwt;

namespace FinAI.WebPortal.Middleware
{
    public class JwtRefreshMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtRefreshMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuthenticationService authService)
        {
            // 1. Lấy Access Token từ Cookie
            var accessToken = context.Request.Cookies["AccessToken"];

            // Biến tạm để lưu token cuối cùng sẽ dùng (cũ hoặc mới)
            string tokenToUse = accessToken;

            if (!string.IsNullOrEmpty(accessToken))
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                try
                {
                    // Đọc hạn sử dụng của Token
                    var jwtToken = tokenHandler.ReadJwtToken(accessToken);
                    var expirationTime = jwtToken.ValidTo;

                    // 2. Logic Refresh: Nếu sắp hết hạn (< 5 phút) thì đổi mới
                    if (expirationTime < DateTime.UtcNow.AddMinutes(5))
                    {
                        var refreshToken = context.Request.Cookies["RefreshToken"];

                        if (!string.IsNullOrEmpty(refreshToken))
                        {
                            var result = await authService.RefreshTokenAsync(refreshToken);

                            if (result.Success)
                            {
                                tokenToUse = result.AccessToken;

                                var isHttps = context.Request.IsHttps;

                                context.Response.Cookies.Append("AccessToken", result.AccessToken!, new CookieOptions
                                {
                                    HttpOnly = true,
                                    Secure = isHttps, // Tự động nhận diện: true nếu https, false nếu http
                                    SameSite = SameSiteMode.Strict,
                                    Expires = result.ExpiresAt
                                });

                                context.Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
                                {
                                    HttpOnly = true,
                                    Secure = isHttps, 
                                    SameSite = SameSiteMode.Strict,
                                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                                });
                            }
                        }
                    }
                }
                catch
                {
                    // Token lỗi thì kệ, Controller sẽ chặn 401 sau
                }
            }

            // ==================================================================
            // 3. QUAN TRỌNG: GẮN TOKEN VÀO HEADER
            // ==================================================================
            if (!string.IsNullOrEmpty(tokenToUse) && !context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Request.Headers.Add("Authorization", "Bearer " + tokenToUse);
            }
            // ==================================================================

            await _next(context);
        }
    }

    public static class JwtRefreshMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtRefresh(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<JwtRefreshMiddleware>();
        }
    }
}
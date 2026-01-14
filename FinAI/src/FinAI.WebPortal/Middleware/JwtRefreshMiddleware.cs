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
            var accessToken = context.Request.Cookies["AccessToken"];

            if (!string.IsNullOrEmpty(accessToken))
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                
                try
                {
                    var jwtToken = tokenHandler.ReadJwtToken(accessToken);
                    var expirationTime = jwtToken.ValidTo;

                    // If token expires in less than 5 minutes, refresh it
                    if (expirationTime < DateTime.UtcNow.AddMinutes(5))
                    {
                        var refreshToken = context.Request.Cookies["RefreshToken"];
                        
                        if (!string.IsNullOrEmpty(refreshToken))
                        {
                            var result = await authService.RefreshTokenAsync(refreshToken);

                            if (result.Success)
                            {
                                // Update cookies with new tokens
                                context.Response.Cookies.Append("AccessToken", result.AccessToken!, new CookieOptions
                                {
                                    HttpOnly = true,
                                    Secure = true,
                                    SameSite = SameSiteMode.Strict,
                                    Expires = result.ExpiresAt
                                });

                                context.Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
                                {
                                    HttpOnly = true,
                                    Secure = true,
                                    SameSite = SameSiteMode.Strict,
                                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                                });
                            }
                        }
                    }
                }
                catch
                {
                    // Token is invalid or expired, ignore and continue
                }
            }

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

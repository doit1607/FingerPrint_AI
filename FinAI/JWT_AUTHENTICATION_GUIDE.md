# JWT Authentication Implementation Guide

## T?ng quan thay ??i

H? th?ng authentication ?ã ???c chuy?n ??i t? **Session-based** sang **JWT-based authentication**.

## Các thay ??i chính

### 1. **NuGet Packages ?ã thêm**
- `Microsoft.IdentityModel.Tokens` (8.15.0) - Services project
- `System.IdentityModel.Tokens.Jwt` (8.15.0) - Services project  
- `Microsoft.AspNetCore.Authentication.JwtBearer` (8.0.0) - WebPortal project

### 2. **Files m?i ???c t?o**

#### Services Layer
- `src/Services/IJwtService.cs` - Interface cho JWT operations
- `src/Services/JwtService.cs` - Implementation JWT service

#### ViewModels
- `src/FinAI.ViewModels/JwtSettings.cs` - JWT configuration model
- `src/FinAI.ViewModels/AuthResponseViewModel.cs` - Response model cho authentication

#### Middleware
- `src/FinAI.WebPortal/Middleware/JwtRefreshMiddleware.cs` - Auto-refresh JWT tokens

### 3. **Files ?ã c?p nh?t**

- `src/Services/IAuthenticationService.cs` - Interface methods tr? v? `AuthResponseViewModel`
- `src/Services/AuthenticationService.cs` - Logic t?o JWT tokens khi login/register
- `src/FinAI.WebPortal/Controllers/AuthenticationController.cs` - S? d?ng cookies ?? l?u tokens
- `src/FinAI.WebPortal/Program.cs` - C?u hình JWT authentication thay vì session
- `src/FinAI.WebPortal/appsettings.json` - Thêm JwtSettings configuration

## Cách ho?t ??ng

### Authentication Flow

1. **Login/Register**:
   - User g?i credentials
   - Server validate và t?o 2 tokens:
     - **Access Token**: Th?i h?n 60 phút (JWT)
     - **Refresh Token**: Th?i h?n 7 ngày (Random string, l?u DB)
   - Tokens ???c l?u trong **HttpOnly cookies** (b?o m?t h?n localStorage)

2. **Authorized Requests**:
   - Browser t? ??ng g?i cookies
   - Middleware ??c Access Token t? cookie
   - JWT middleware validate token
   - Claims t? token ???c populate vào `User` object

3. **Auto Token Refresh**:
   - `JwtRefreshMiddleware` ki?m tra expiration
   - N?u token s?p h?t h?n (< 5 phút), t? ??ng refresh
   - User không b? logout b?t ng?

4. **Logout**:
   - Revoke refresh token trong database
   - Xóa cookies

### Security Features

? **HttpOnly Cookies**: Tokens không th? truy c?p t? JavaScript (ch?ng XSS)  
? **Secure Flag**: Ch? g?i qua HTTPS  
? **SameSite Strict**: Ch?ng CSRF attacks  
? **Refresh Token Rotation**: M?i l?n refresh t?o token m?i  
? **Token Revocation**: Có th? revoke tokens trong database

## S? d?ng trong Controller

### Protect Controller/Action v?i [Authorize]

```csharp
[Authorize] // Yêu c?u user ph?i ??ng nh?p
public class ProfileController : Controller
{
    public IActionResult Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var name = User.FindFirst(ClaimTypes.Name)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        
        return View();
    }
}
```

### Role-based Authorization

```csharp
[Authorize(Roles = "Admin")] // Ch? Admin
public IActionResult AdminPanel() => View();

[Authorize(Roles = "Admin,Manager")] // Admin ho?c Manager
public IActionResult Reports() => View();
```

### Claims available trong User object

- `ClaimTypes.NameIdentifier` ? UserId
- `ClaimTypes.Email` ? Email
- `ClaimTypes.Name` ? Full Name
- `ClaimTypes.GivenName` ? FirstName
- `ClaimTypes.Surname` ? LastName
- `ClaimTypes.Role` ? RoleName
- `ClaimTypes.MobilePhone` ? PhoneNumber
- `"RoleId"` ? RoleId

## API Endpoints

### Authentication

- `POST /Authentication/Login` - ??ng nh?p
- `POST /Authentication/Register` - ??ng ký
- `POST /Authentication/Logout` - ??ng xu?t
- `POST /Authentication/RefreshToken` - Refresh access token
- `GET /Authentication/CheckAuth` - Ki?m tra authentication status

## Configuration

### appsettings.json

```json
{
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "FinAI.WebPortal",
    "Audience": "FinAI.Users",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

?? **QUAN TR?NG**: Trong production, ??t `Secret` trong **Environment Variables** ho?c **Azure Key Vault**, không hard-code trong appsettings.json!

## Migration Notes

### Lo?i b? Session

Session middleware ?ã ???c lo?i b?. N?u có code c? s? d?ng `HttpContext.Session`, c?n c?p nh?t:

**Tr??c (Session):**
```csharp
var userId = HttpContext.Session.GetString("UserId");
```

**Sau (JWT Claims):**
```csharp
var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
```

## Testing

### Test Login via Postman/curl

```bash
curl -X POST https://localhost:7xxx/Authentication/Login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "user@example.com",
    "password": "password123"
  }'
```

Response:
```json
{
  "success": true,
  "message": "??ng nh?p thành công",
  "user": {
    "userId": 1,
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "fullName": "John Doe",
    "role": "Customer"
  }
}
```

## Troubleshooting

### Issue: 401 Unauthorized trên các protected endpoints

? Ki?m tra Access Token có trong cookie không  
? Ki?m tra token ch?a expire  
? Ki?m tra `[Authorize]` attribute ?ã ???c thêm  

### Issue: Token không t? ??ng refresh

? Ki?m tra `UseJwtRefresh()` middleware ?ã ???c thêm trong `Program.cs`  
? Ki?m tra Refresh Token còn h?n trong database  

### Issue: Cookies không ???c set

? Ki?m tra ?ng d?ng ch?y qua HTTPS  
? Ki?m tra `Secure = true` trong cookie options  

## Best Practices

1. **Luôn dùng HTTPS** trong production
2. **Rotate JWT Secret** ??nh k?
3. **Monitor refresh token usage** ?? phát hi?n b?t th??ng
4. **Implement token blacklist** n?u c?n revoke access tokens ngay l?p t?c
5. **Log authentication events** ?? audit

## Frontend Integration

### JavaScript Example (cho AJAX calls)

```javascript
// Token ???c g?i t? ??ng qua cookies, không c?n thêm header
fetch('/api/protected-endpoint', {
    method: 'GET',
    credentials: 'include' // Important: send cookies
})
.then(response => response.json())
.then(data => console.log(data));
```

### Handle 401 Unauthorized

```javascript
fetch('/api/endpoint', { credentials: 'include' })
.then(response => {
    if (response.status === 401) {
        // Token expired, try refresh
        return fetch('/Authentication/RefreshToken', {
            method: 'POST',
            credentials: 'include'
        })
        .then(refreshResponse => {
            if (refreshResponse.ok) {
                // Retry original request
                return fetch('/api/endpoint', { credentials: 'include' });
            } else {
                // Refresh failed, redirect to login
                window.location.href = '/Authentication/Login';
            }
        });
    }
    return response;
})
.then(response => response.json())
.then(data => console.log(data));
```

---

**L?u ý**: H? th?ng này t??ng thích v?i c? **Razor Pages** và **API endpoints**. Tokens ???c l?u trong cookies nên không c?n thay ??i frontend code nhi?u.

using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;


namespace FinAI.Services;
public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var message = new MimeKit.MimeMessage();
        message.From.Add(new MailboxAddress("FinAI System", "hieple100704@gmail.com"));
        message.To.Add(new MailboxAddress("", email));
        message.Subject = subject;

        var bodyBuilder = new BodyBuilder { HtmlBody = htmlMessage };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            // Kết nối tới server SMTP của Gmail (Port 587)
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

            // ĐĂNG NHẬP: Sử dụng Email và App Password (mật khẩu ứng dụng 16 ký tự)
            await client.AuthenticateAsync("hieple100704@gmail.com", "YOUR_GMAIL_APP_PASSWORD");

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            // Log lỗi tại đây
            throw new Exception("Lỗi gửi email: " + ex.Message);
        }
    }
}
using MailKit.Net.Smtp;
using MimeKit;

namespace TimTroProMaxApplication.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(
                    _configuration["EmailSettings:FromName"],
                    _configuration["EmailSettings:FromEmail"]));
                email.To.Add(new MailboxAddress("", to));
                email.Subject = subject;

                email.Body = new TextPart("html")
                {
                    Text = body
                };

                if (!int.TryParse(_configuration["EmailSettings:SmtpPort"], out var smtpPort))
                {
                    return false;
                }

                using var client = new SmtpClient();
                await client.ConnectAsync(_configuration["EmailSettings:SmtpServer"], smtpPort, false);
                await client.AuthenticateAsync(_configuration["EmailSettings:SmtpUsername"],
                    _configuration["EmailSettings:SmtpPassword"]);
                await client.SendAsync(email);
                await client.DisconnectAsync(true);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SendVerificationEmailAsync(string to, string token)
        {
            var verificationUrl = BuildPublicUrl("/Auth/VerifyEmail", token);
            if (verificationUrl == null)
            {
                return false;
            }

            var subject = "Xác thực email - Trover";
            var body = $@"
                <h2>Chào mừng đến với Trover!</h2>
                <p>Vui lòng click vào link sau để xác thực email:</p>
                <a href='{verificationUrl}'>Xác thực email</a>
                <p>Link này sẽ hết hạn sau 24 giờ.</p>
            ";

            return await SendEmailAsync(to, subject, body);
        }

        public async Task<bool> SendPasswordResetEmailAsync(string to, string token)
        {
            var resetUrl = BuildPublicUrl("/Auth/ResetPassword", token);
            if (resetUrl == null)
            {
                return false;
            }

            var subject = "Đặt lại mật khẩu - Trover";
            var body = $@"
                <h2>Đặt lại mật khẩu</h2>
                <p>Bạn đã yêu cầu đặt lại mật khẩu. Click vào link sau:</p>
                <a href='{resetUrl}'>Đặt lại mật khẩu</a>
                <p>Link này sẽ hết hạn sau 1 giờ.</p>
            ";

            return await SendEmailAsync(to, subject, body);
        }

        private string? BuildPublicUrl(string path, string token)
        {
            var baseUrl = _configuration["Api:BaseUrl"]?.TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return null;
            }

            return $"{baseUrl}{path}?token={Uri.EscapeDataString(token)}";
        }
    }
}


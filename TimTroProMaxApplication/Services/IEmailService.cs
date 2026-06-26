namespace TimTroProMaxApplication.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
        Task<bool> SendVerificationEmailAsync(string to, string token);
        Task<bool> SendPasswordResetEmailAsync(string to, string token);
    }
}

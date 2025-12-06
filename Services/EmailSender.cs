using Microsoft.AspNetCore.Identity.UI.Services;

namespace Assignment1.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Log the email (for demo purposes - in production, use real email service)
            _logger.LogInformation("Email sent to {Email}: {Subject}", email, subject);
            _logger.LogInformation("Message: {Message}", htmlMessage);
            
            // For demo: just return completed task
            // In production: use SendGrid, SMTP, etc.
            return Task.CompletedTask;
        }
    }
}
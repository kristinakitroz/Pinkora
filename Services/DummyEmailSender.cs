using Microsoft.AspNetCore.Identity.UI.Services;

namespace Pinkora.Services
{
    public class DummyEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // For demo/project: do nothing
            return Task.CompletedTask;
        }
    }
}

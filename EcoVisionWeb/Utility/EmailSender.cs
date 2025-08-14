using Microsoft.AspNetCore.Identity.UI.Services;

namespace EcoVision.Utility {
    public class EmailSender : IEmailSender {
        public Task SendEmailAsync(string email, string subject, string htmlMessage) {
            //logic to send email
            return Task.CompletedTask;
        }
    }
}

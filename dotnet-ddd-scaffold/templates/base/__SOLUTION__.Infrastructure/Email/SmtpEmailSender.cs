using Microsoft.Extensions.Logging;
using System.Net.Mail;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure.Email;

public class SmtpEmailSender(ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly ILogger<SmtpEmailSender> _logger = logger;

    public async Task SendEmailAsync(string to, string from, string subject, string body)
    {
        var emailClient = new SmtpClient("localhost");
        var message = new MailMessage
        {
            From = new MailAddress(from),
            Subject = subject,
            Body = body
        };
        message.To.Add(new MailAddress(to));
        await emailClient.SendMailAsync(message);
        _logger.LogWarning("Sending email to {ToEmail} from {FromEmail} with subject {EmailSubject}.", to, from, subject);
    }
}

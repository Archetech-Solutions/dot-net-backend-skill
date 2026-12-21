using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure.Email;

public class FakeEmailSender : IEmailSender
{
    public Task SendEmailAsync(string to, string from, string subject, string body)
    {
        return Task.CompletedTask;
    }
}

using Azure;
using Azure.Communication.Email;

public interface IEmailService
{
    Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlContent
    );
}

public class EmailService : IEmailService
{
    private readonly EmailClient _emailClient;
    private readonly string _senderAddress;

    public EmailService(
        EmailClient emailClient,
        IConfiguration configuration)
    {
        _emailClient = emailClient;

        _senderAddress = configuration["Email:SenderAddress"]
            ?? throw new InvalidOperationException(
                "Email sender address is missing.");
    }

    public async Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlContent)
    {
        await _emailClient.SendAsync(
            WaitUntil.Started, // Completed
            _senderAddress,
            recipient,
            subject,
            htmlContent
        );
    }
}
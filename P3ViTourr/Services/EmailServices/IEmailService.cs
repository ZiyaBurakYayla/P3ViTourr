namespace P3ViTourr.Services.EmailServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(string receiverEmail, string subject, string message);
    }
}

namespace WebApi2_AuthApi_.Services_Contracts
{
    public interface IEmailService
    {
        public Task<bool> SendEmailAsync(string toEmail, string subject, string body);
        public Task<bool> SendVerificationEmailAsync(string toEmail,string target);



    }
}

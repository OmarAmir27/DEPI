
using Ecommerce_Project.Models;
using NuGet.Common;
using WebApi2_AuthApi_.Services_Contracts;

namespace WebApi2_AuthApi_.Services
{
    public class EmailBodyBuilder : IEmailBodyBuilder
    {
        private readonly IConfiguration configuration;

        public EmailBodyBuilder(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<string> ConfirmEmailBodyAsync(ApplicationUser user, string token)
        {
            var frontendUrl = configuration["frontendUrl"];
            var confirmationLink = $"{frontendUrl}/Account/ConfirmEmail?userId={user.Id}&token={token}";


            var templatePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","EmailTemplates", "ConfirmEmailTemplate.html");
            var body = await File.ReadAllTextAsync(templatePath);

            body = body.Replace("{{UserName}}", user.FullName)
                       .Replace("{{ConfirmationLink}}", confirmationLink).ToString();

            return body;

        }

        public async Task<string> ResetPasswordBodyAsync(ApplicationUser user, string token)
        {
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplates", "ResetPasswordEmailTemplate.html");
            var body = await File.ReadAllTextAsync(templatePath);
            var frontendUrl = configuration["frontendUrl"];
            var confirmationLink = $"{frontendUrl}/Account/ConfirmResetEmail?userId={user.Id}&token={token}";


            body = body.Replace("{{UserName}}", user.FullName)
                       .Replace("{{ConfirmationLink}}", confirmationLink).ToString();

            return body;
        }
    }
}

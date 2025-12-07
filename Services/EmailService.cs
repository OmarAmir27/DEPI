using Ecommerce_Project.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using MimeKit;
using WebApi2_AuthApi_.Services_Contracts;

namespace WebApi2_AuthApi_.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration configuration;
        private readonly IEmailBodyBuilder emailBodyBuilder;
        private readonly UserManager<ApplicationUser> userManager;

        public EmailService(IConfiguration configuration, IEmailBodyBuilder emailBody, UserManager<ApplicationUser> userManager)
        {
            this.configuration = configuration;
            this.emailBodyBuilder = emailBody;
            this.userManager = userManager;

        }

        public async Task<bool> SendVerificationEmailAsync(string toEmail,string target)
        {
            var user = await userManager.FindByEmailAsync(toEmail);

            if (user == null)
            {
                return false;
            }

            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            token = System.Web.HttpUtility.UrlEncode(token);


            if(target.ToLower() == "register")
            {
            var  body = await emailBodyBuilder.ConfirmEmailBodyAsync(user, token);
                return await SendEmailAsync(toEmail, "Email Verification", body);


            }

            else if(target.ToLower() == "reset")
            {

             var   body = await emailBodyBuilder.ResetPasswordBodyAsync(user, token);

             return await SendEmailAsync(toEmail, "Email Verification", body);
        
            }
            return false;
        }


        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Tech Store", configuration["EmailSettings:from"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(configuration["EmailSettings:from"], configuration["EmailSettings:password"]);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);


            return true;
        }


    }
}

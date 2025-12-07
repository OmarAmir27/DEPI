using Ecommerce_Project.Models;
namespace WebApi2_AuthApi_.Services_Contracts
{
    public interface IEmailBodyBuilder
    {

        Task<string> ConfirmEmailBodyAsync(ApplicationUser user, string token);
        Task<string> ResetPasswordBodyAsync(ApplicationUser user, string token);


    }
}

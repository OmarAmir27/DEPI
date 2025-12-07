using Ecommerce_Project.View_Models;

namespace Ecommerce_Project.Services
{
    public interface IAuthService
    {

        public Task<bool> LoginAsync(LoginViewModel model);
        public Task<bool> RegisterAsync(RegisterViewModel model);
        public Task<bool> ConfirmEmailAsync(string userId, string token);
        public Task<bool> ForgetPasswordAsync(string email);
        public Task<bool> ResetPasswordAsync(string token, ResetPasswordViewModel model);

    }
}

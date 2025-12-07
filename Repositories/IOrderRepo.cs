using Ecommerce_Project.View_Models;

namespace Ecommerce_Project.Repositories
{
    public interface IOrderRepo
    {
        public Task PlaceOrderAsync(string userId, CheckoutViewModel model);
    }
}

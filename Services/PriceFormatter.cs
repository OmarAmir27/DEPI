namespace Ecommerce_Project.Services
{
    public static class PriceFormatter
    {
        public static string PriceFormat(this decimal? price)
        {
            return price?.ToString("#.##");
        }
        public static string PriceFormat(this decimal price)
        {
            return price.ToString("#.##");
        }
    }
}

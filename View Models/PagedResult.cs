namespace Ecommerce_Project.View_Models
{
    public class PagedResult <T>
    {
            public int CurrentPage { get; set; }
            public int PageSize { get; set; }
            public int TotalPages { get; set; }
            public int TotalRecords { get; set; }
            public List<T> Result { get; set; } = new List<T>();

            public decimal? maxPricePlaceHolder { get; set; }
    }


    
}

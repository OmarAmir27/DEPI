using System;
using System.Collections.Generic;

namespace Ecommerce_Project.Models;

public partial class ProductCategory
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<SubCategory> SubCategories { get; } = new List<SubCategory>();

}

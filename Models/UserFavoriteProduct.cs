using System;
using System.Collections.Generic;

namespace Ecommerce_Project.Models;

public partial class UserFavoriteProduct
{
    public string UserId { get; set; } = null!;

    public int ProductId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual ApplicationUser User { get; set; } = null!;
}

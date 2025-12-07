using System;
using System.Collections.Generic;

namespace Ecommerce_Project.Models;

public partial class Cart
{
    public int CartId { get; set; }

    public string UserId { get; set; } = null!;

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ApplicationUser User { get; set; } = null!;
}

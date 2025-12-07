using System;
using System.Collections.Generic;

namespace Ecommerce_Project.Models;

public partial class Address
{
    public int AddressId { get; set; }
    public string? Tiltle { get; set; }

    public string UserId { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string City { get; set; } = null!;

    public string DetailedAddress { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ApplicationUser User { get; set; } = null!;

    public bool? IsDefault { get; set; } = false;

    public string PhoneNumber { get; set; } = null!;
}

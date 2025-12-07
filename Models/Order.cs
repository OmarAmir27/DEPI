using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce_Project.Models;

public partial class Order
{
    [Key]
    public int OrderId { get; set; }

    public string UserId { get; set; } = null!;

    public string OrderNo { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public decimal OrderAmount { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual TrackingDetail TrackingDetails { get; set; } = null!;

    public virtual ApplicationUser User { get; set; } = null!;

    [ForeignKey("Address")]
    public int AddressId { get; set; }
    public Address Address{ get; set; } = null!;

}

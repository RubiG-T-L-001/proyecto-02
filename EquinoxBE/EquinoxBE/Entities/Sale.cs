using System;
using System.Collections.Generic;

namespace EquinoxBE.Entities;

public partial class Sale
{
    public int Id { get; set; }

    public DateTime? SaleDate { get; set; }

    public decimal TotalAmount { get; set; }

    public int CustomerId { get; set; }

    public int UserId { get; set; }

    public string? Status { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();

    public virtual AccountUser User { get; set; } = null!;
}

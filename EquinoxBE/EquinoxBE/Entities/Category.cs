using System;
using System.Collections.Generic;

namespace EquinoxBE.Entities;

public partial class Category
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

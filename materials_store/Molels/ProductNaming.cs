using System;
using System.Collections.Generic;

namespace materials_store.Molels;

public partial class ProductNaming
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

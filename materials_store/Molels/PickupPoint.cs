using System;
using System.Collections.Generic;

namespace materials_store.Molels;

public partial class PickupPoint
{
    public int Id { get; set; }

    public string PostIndex { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string House { get; set; } = null!;

    public string FullAddress => $"{PostIndex}, {City}, {Street}, {House}";

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

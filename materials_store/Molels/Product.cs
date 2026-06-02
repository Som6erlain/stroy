using System;
using System.Collections.Generic;
using System.IO;

namespace materials_store.Molels;

public partial class Product
    
{
    public Product() { }

    public Product(string article, int nameId, int measureUnitId, decimal price, int supplierId, int manufacturerId, int categoryId, int discount, int quantity, string description, string? image)
    {
        Article = article;
        NameId = nameId;
        MeasureUnitId = measureUnitId;
        Price = price;
        SupplierId = supplierId;
        ManufacturerId = manufacturerId;
        CategoryId = categoryId;
        Discount = discount;
        Quantity = quantity;
        Description = description;
        Image = image;
    }

    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public int NameId { get; set; }

    public int MeasureUnitId { get; set; }

    public decimal Price { get; set; }

    public int SupplierId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int Discount { get; set; }

    public int Quantity { get; set; }

    public string Description { get; set; } = null!;

    public string? Image { get; set; }
    public string ImagePath => Image != null ? Path.Combine(Directory.GetCurrentDirectory(), "Images", Image) : Path.Combine(Directory.GetCurrentDirectory(), "Images", "picture.png");
    public bool IsHighDiscount => Discount > 12;
    public bool IsDiscount => Discount > 0;
    public bool IsInStock => Quantity > 0;
    public decimal PriceWithDiscount => Math.Round(Price - Price / 100 * Discount, 2);

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual MeasureUnit MeasureUnit { get; set; } = null!;

    public virtual ProductNaming Name { get; set; } = null!;

    public virtual ICollection<OrdersProduct> OrdersProducts { get; set; } = new List<OrdersProduct>();

    public virtual Supplier Supplier { get; set; } = null!;
}

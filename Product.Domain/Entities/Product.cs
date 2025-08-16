using System;

namespace Product.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public double Price { get; set; }
    public bool? IsDelete { get; set; } = false;
    public DateTime? Created { get; set; } = DateTime.UtcNow;
    public DateTime? Updated { get; set;} = DateTime.UtcNow;
}

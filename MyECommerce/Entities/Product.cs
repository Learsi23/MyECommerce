using System.ComponentModel.DataAnnotations;

namespace MyECommerce.Entities;

public class Product
{
    public int ProductId { get; set; }
    [Required]
    public string Name { get; set; } = null!;
    [Required]
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string ImangeName { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}

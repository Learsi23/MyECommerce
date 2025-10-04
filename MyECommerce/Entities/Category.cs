using System.ComponentModel.DataAnnotations;

namespace MyECommerce.Entities;

public class Category
{

    public int CategoryId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; }

}

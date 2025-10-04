using System.ComponentModel.DataAnnotations;

namespace MyECommerce.Entities;

public class User
{

    public int UserId { get; set; }
    [Required]
    public string FullName { get; set; } = null!;
    [Required]
    public string Email { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
    [Required]
    public string Type { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } 
}

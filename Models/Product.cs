using System.ComponentModel.DataAnnotations;

namespace CatalogoProductosAPI.Models
{
    public class Product
    {

    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    public bool Status { get; set; } = true;

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    }
}

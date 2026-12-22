using System.ComponentModel.DataAnnotations;

namespace ProductApiDemo.Models;

public class ProductInput
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal? Price { get; set; }

    [Required, Range(0, 100000)]
    public int? Stock { get; set; }
}


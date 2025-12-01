using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HaBinhMinhlt_231230841.Models;

public partial class Product
{
    public string ProductId { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string CategoryId { get; set; } = null!;

    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Price must be a number")]
    [Range (0, 100, ErrorMessage = "Price must be between 0 and 100")]
    public decimal ProductPrice { get; set; }

    [RegularExpression(@".*\.(jpg|png|gif|tiff)", ErrorMessage = "phai co dang...")]
    public string? ProductImage { get; set; }

    public int ProductPublication { get; set; }

    public virtual Category Category { get; set; } = null!;
}

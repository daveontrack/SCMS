using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.DTOs;

public class CreateProductRequest
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Guid CategoryId { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string Unit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CostPrice { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal SellingPrice { get; set; }
}

public class UpdateProductRequest
{
    [StringLength(50, MinimumLength = 1)]
    public string? Sku { get; set; }

    [StringLength(200, MinimumLength = 1)]
    public string? Name { get; set; }

    public Guid? CategoryId { get; set; }

    [StringLength(20, MinimumLength = 1)]
    public string? Unit { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? CostPrice { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? SellingPrice { get; set; }

    public bool? IsActive { get; set; }
}

public class ProductResponse
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal CurrentStock { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

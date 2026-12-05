using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class DiscountResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DiscountType Type { get; set; }
    public DiscountScope Scope { get; set; }
    public decimal Value { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public decimal? MaxDiscount { get; set; }
}

public class CreateDiscountRequest
{
    public string Name { get; set; } = string.Empty;
    public DiscountType Type { get; set; }
    public DiscountScope Scope { get; set; }
    public decimal Value { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal? MaxDiscount { get; set; }
}

public class UpdateDiscountRequest : CreateDiscountRequest { }
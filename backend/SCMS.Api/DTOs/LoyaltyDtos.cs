namespace SCMS.Api.DTOs;

public class LoyaltySummaryResponse
{
    public Guid CustomerId { get; set; }
    public int PointsBalance { get; set; }
    public int TotalEarned { get; set; }
    public int TotalRedeemed { get; set; }
}

public class LoyaltyTransactionResponse
{
    public Guid Id { get; set; }
    public Guid LoyaltyAccountId { get; set; }
    public Guid? SaleId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Points { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
}
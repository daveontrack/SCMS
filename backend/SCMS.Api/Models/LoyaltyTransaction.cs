using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class LoyaltyTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid LoyaltyAccountId { get; set; }
    public LoyaltyAccount? LoyaltyAccount { get; set; }

    public Guid? SaleId { get; set; }
    public Sale? Sale { get; set; }

    public LoyaltyTransactionType Type { get; set; }

    public int Points { get; set; } // signed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
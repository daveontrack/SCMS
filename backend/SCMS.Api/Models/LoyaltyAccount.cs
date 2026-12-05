using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class LoyaltyAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int PointsBalance { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<LoyaltyTransaction> Transactions { get; set; } = new();
}
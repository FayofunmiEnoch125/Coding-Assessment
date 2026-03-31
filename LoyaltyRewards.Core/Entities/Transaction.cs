using LoyaltyRewards.Core.Enums;

namespace LoyaltyRewards.Core.Entities;

public class Transaction
{
    public int TransactionId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string TransactionTypeString { get; set; } = string.Empty; 
    public decimal Amount { get; set; }
    public decimal DiscountedAmount { get; set; }
    public decimal Rate { get; set; }
    public DateTime TransactionDate { get; set; }
    public int PointsEarned { get; set; }

    public TransactionType Type => Enum.TryParse<TransactionType>(TransactionTypeString, true, out var type) 
        ? type 
        : TransactionType.Transfer;
}

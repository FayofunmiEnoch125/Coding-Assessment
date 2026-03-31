using LoyaltyRewards.Core.Enums;

namespace LoyaltyRewards.Core.Entities;

public class Customer
{
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerTypeString { get; set; } = string.Empty; 
    public DateTime DateCreated { get; set; }

    public CustomerType Type => CustomerTypeString.Equals("BUSINESS", StringComparison.OrdinalIgnoreCase) 
        ? CustomerType.Business 
        : CustomerType.Retail;

    public int TenureInYears => (int)((DateTime.UtcNow - DateCreated).TotalDays / 365.25);
    public bool HasTenureMultiplier => TenureInYears > 4;
}

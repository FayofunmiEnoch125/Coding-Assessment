namespace LoyaltyRewards.Application.DTOs;

public class TransactionResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int PointsEarned { get; set; }
}

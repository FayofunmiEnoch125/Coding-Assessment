namespace LoyaltyRewards.Core.Interfaces;

public interface IIdempotencyRepository
{
    Task<bool> HasKeyAsync(Guid idempotencyKey);
    Task<string?> GetResponseAsync(Guid idempotencyKey);
    Task SaveKeyAsync(Guid idempotencyKey, int statusCode, string responseBody);
}

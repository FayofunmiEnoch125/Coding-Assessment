using System.Data;
using Dapper;
using LoyaltyRewards.Core.Interfaces;
using LoyaltyRewards.Infrastructure.Data;

namespace LoyaltyRewards.Infrastructure.Repositories;

public class IdempotencyRepository : IIdempotencyRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public IdempotencyRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> HasKeyAsync(Guid idempotencyKey)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<bool>(
            "SELECT CAST(CASE WHEN COUNT(*) > 0 THEN 1 ELSE 0 END AS BIT) FROM IdempotencyKeys WHERE IdempotencyKey = @Key",
            new { Key = idempotencyKey });
    }

    public async Task<string?> GetResponseAsync(Guid idempotencyKey)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<string>(
            "SELECT ResponseBody FROM IdempotencyKeys WHERE IdempotencyKey = @Key",
            new { Key = idempotencyKey });
    }

    public async Task SaveKeyAsync(Guid idempotencyKey, int statusCode, string responseBody)
    {
        using var connection = _connectionFactory.CreateConnection();
        string sql = @"
            INSERT INTO IdempotencyKeys (IdempotencyKey, CreatedAt, ResponseStatusCode, ResponseBody) 
            VALUES (@Key, @CreatedAt, @StatusCode, @ResponseBody)";
        await connection.ExecuteAsync(sql, new 
        { 
            Key = idempotencyKey, 
            CreatedAt = DateTime.UtcNow, 
            StatusCode = statusCode, 
            ResponseBody = responseBody 
        });
    }
}

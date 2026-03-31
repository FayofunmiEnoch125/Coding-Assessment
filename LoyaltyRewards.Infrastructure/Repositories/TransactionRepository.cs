using System.Data;
using Dapper;
using LoyaltyRewards.Core.Entities;
using LoyaltyRewards.Core.Interfaces;
using LoyaltyRewards.Infrastructure.Data;

namespace LoyaltyRewards.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public TransactionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateTransactionAsync(Transaction transaction)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        string getIdSql = "ISNULL((SELECT MAX(TransactionId) FROM TransactionData), 0) + 1";
        string sql = $@"
            INSERT INTO TransactionData (TransactionId, AccountNumber, TransactionType, Amount, DiscountedAmount, Rate, TransactionDate, PointsEarned)
            VALUES (({getIdSql}), @AccountNumber, @TransactionTypeString, @Amount, @DiscountedAmount, @Rate, @TransactionDate, @PointsEarned);
        ";
        return await connection.ExecuteAsync(sql, transaction);
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByAccountNumberAsync(string accountNumber)
    {
        using var connection = _connectionFactory.CreateConnection();
        string sql = "SELECT * FROM TransactionData WHERE AccountNumber = @AccountNumber";
        return await connection.QueryAsync<Transaction>(sql, new { AccountNumber = accountNumber });
    }
}

using System.Data;
using Dapper;
using LoyaltyRewards.Core.Entities;
using LoyaltyRewards.Core.Interfaces;
using LoyaltyRewards.Infrastructure.Data;

namespace LoyaltyRewards.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AccountRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Account?> GetAccountByNumberAsync(string accountNumber)
    {
        using var connection = _connectionFactory.CreateConnection();
        string sql = "SELECT * FROM AccountData WHERE AccountNumber = @AccountNumber";
        return await connection.QuerySingleOrDefaultAsync<Account>(sql, new { AccountNumber = accountNumber });
    }

    public async Task UpdateAccountBalanceAsync(string accountNumber, decimal newBalance)
    {
        using var connection = _connectionFactory.CreateConnection();
        string sql = "UPDATE AccountData SET AccountBalance = @NewBalance WHERE AccountNumber = @AccountNumber";
        await connection.ExecuteAsync(sql, new { NewBalance = newBalance, AccountNumber = accountNumber });
    }
}

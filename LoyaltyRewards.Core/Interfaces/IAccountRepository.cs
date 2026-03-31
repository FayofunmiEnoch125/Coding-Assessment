using LoyaltyRewards.Core.Entities;

namespace LoyaltyRewards.Core.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetAccountByNumberAsync(string accountNumber);
    Task UpdateAccountBalanceAsync(string accountNumber, decimal newBalance);
}

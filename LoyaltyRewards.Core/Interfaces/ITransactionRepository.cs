using LoyaltyRewards.Core.Entities;

namespace LoyaltyRewards.Core.Interfaces;

public interface ITransactionRepository
{
    Task<int> CreateTransactionAsync(Transaction transaction);
    Task<IEnumerable<Transaction>> GetTransactionsByAccountNumberAsync(string accountNumber);
}

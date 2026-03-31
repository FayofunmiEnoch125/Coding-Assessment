using LoyaltyRewards.Core.Entities;

namespace LoyaltyRewards.Core.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetCustomerByIdAsync(long customerId);
    Task<bool> HasCustomerReceivedCashbackThisMonthAsync(long customerId, int year, int month);
    Task MarkCashbackAwardedAsync(long customerId, int year, int month);
    
    Task<bool> HasCustomerReceivedAirtimeThisMonthAsync(long customerId, int year, int month);
    Task MarkAirtimeAwardedAsync(long customerId, int year, int month);
    
    Task<int> GetQualifyingTransferCountThisMonthAsync(long customerId, int year, int month);
    Task IncrementQualifyingTransferCountAsync(long customerId, int year, int month);
    
    Task<int> GetMonthlyPointsAsync(long customerId, int year, int month);
    Task AddMonthlyPointsAsync(long customerId, int year, int month, int points);
    
    Task<int> GetTenureMultiplierTransfersThisMonthAsync(long customerId, int year, int month);
    Task IncrementTenureMultiplierTransfersAsync(long customerId, int year, int month);
}

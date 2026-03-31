using LoyaltyRewards.Application.DTOs;

namespace LoyaltyRewards.Application.Interfaces;

public interface ITransactionService
{
    Task<TransactionResponse> TransferAsync(TransferRequest request);
    Task<TransactionResponse> AirtimePurchaseAsync(AirtimeRequest request);
}

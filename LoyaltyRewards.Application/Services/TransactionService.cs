using LoyaltyRewards.Application.DTOs;
using LoyaltyRewards.Application.Interfaces;
using LoyaltyRewards.Core.Entities;
using LoyaltyRewards.Core.Enums;
using LoyaltyRewards.Core.Interfaces;

namespace LoyaltyRewards.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(
        ICustomerRepository customerRepository,
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository)
    {
        _customerRepository = customerRepository;
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<TransactionResponse> TransferAsync(TransferRequest request)
    {
        if (request.Amount <= 0)
            return new TransactionResponse { IsSuccess = false, Message = "Amount must be greater than zero." };

        var sourceAccount = await _accountRepository.GetAccountByNumberAsync(request.SourceAccount);
        if (sourceAccount == null)
            return new TransactionResponse { IsSuccess = false, Message = "Source account not found." };

        if (sourceAccount.AccountBalance < request.Amount)
            return new TransactionResponse { IsSuccess = false, Message = "Insufficient funds." };

        var destAccount = await _accountRepository.GetAccountByNumberAsync(request.DestinationAccount);
        if (destAccount == null)
            return new TransactionResponse { IsSuccess = false, Message = "Destination account not found." };

        var customer = await _customerRepository.GetCustomerByIdAsync(sourceAccount.CustomerId);
        if (customer == null)
            return new TransactionResponse { IsSuccess = false, Message = "Customer not found." };

        // Process funds
        await _accountRepository.UpdateAccountBalanceAsync(sourceAccount.AccountNumber, sourceAccount.AccountBalance - request.Amount);
        await _accountRepository.UpdateAccountBalanceAsync(destAccount.AccountNumber, destAccount.AccountBalance + request.Amount);

        // Evaluate Rewards
        int pointsEarned = await EvaluateTransferRewardsAsync(customer, request.Amount);

        // Save transaction
        var txn = new Transaction
        {
            AccountNumber = request.SourceAccount,
            TransactionTypeString = TransactionType.Transfer.ToString(),
            Amount = request.Amount,
            TransactionDate = DateTime.UtcNow,
            PointsEarned = pointsEarned,
            Rate = 0, // default
            DiscountedAmount = request.Amount
        };
        await _transactionRepository.CreateTransactionAsync(txn);

        return new TransactionResponse
        {
            IsSuccess = true,
            Message = "Transfer successful.",
            PointsEarned = pointsEarned
        };
    }

    public async Task<TransactionResponse> AirtimePurchaseAsync(AirtimeRequest request)
    {
        if (request.Amount <= 0)
            return new TransactionResponse { IsSuccess = false, Message = "Amount must be greater than zero." };

        var sourceAccount = await _accountRepository.GetAccountByNumberAsync(request.SourceAccount);
        if (sourceAccount == null)
            return new TransactionResponse { IsSuccess = false, Message = "Source account not found." };

        if (sourceAccount.AccountBalance < request.Amount)
            return new TransactionResponse { IsSuccess = false, Message = "Insufficient funds." };

        // Process funds
        await _accountRepository.UpdateAccountBalanceAsync(sourceAccount.AccountNumber, sourceAccount.AccountBalance - request.Amount);

        // Save transaction (no points for airtime)
        var txn = new Transaction
        {
            AccountNumber = request.SourceAccount,
            TransactionTypeString = TransactionType.AirtimePurchase.ToString(),
            Amount = request.Amount,
            TransactionDate = DateTime.UtcNow,
            PointsEarned = 0,
            Rate = 0,
            DiscountedAmount = request.Amount
        };
        await _transactionRepository.CreateTransactionAsync(txn);

        return new TransactionResponse
        {
            IsSuccess = true,
            Message = "Airtime purchase successful.",
            PointsEarned = 0
        };
    }

    private async Task<int> EvaluateTransferRewardsAsync(Customer customer, decimal amount)
    {
        int pointsEarned = 0;
        int currentYear = DateTime.UtcNow.Year;
        int currentMonth = DateTime.UtcNow.Month;
        bool isQualifying = false;

        if (customer.Type == CustomerType.Business)
        {
            if (amount > 120000m)
            {
                pointsEarned = 3;
                isQualifying = true;
            }
        }
        else if (customer.Type == CustomerType.Retail)
        {
            if (amount > 25000m)
            {
                pointsEarned = 2;
                isQualifying = true;
            }
        }

        if (!isQualifying)
        {
            return 0; // No points
        }

        // Apply Tenure Multiplier
        if (customer.HasTenureMultiplier)
        {
            int multiplierCount = await _customerRepository.GetTenureMultiplierTransfersThisMonthAsync(customer.CustomerId, currentYear, currentMonth);
            if (multiplierCount < 4)
            {
                pointsEarned *= 2;
                await _customerRepository.IncrementTenureMultiplierTransfersAsync(customer.CustomerId, currentYear, currentMonth);
            }
        }

        // Add Points
        if (pointsEarned > 0)
        {
            await _customerRepository.AddMonthlyPointsAsync(customer.CustomerId, currentYear, currentMonth, pointsEarned);
            
            // Re-fetch monthly points to check thresholds
            int totalPoints = await _customerRepository.GetMonthlyPointsAsync(customer.CustomerId, currentYear, currentMonth);

            if (customer.Type == CustomerType.Business)
            {
                if (totalPoints >= 90)
                {
                    bool cashbackAwarded = await _customerRepository.HasCustomerReceivedCashbackThisMonthAsync(customer.CustomerId, currentYear, currentMonth);
                    if (!cashbackAwarded)
                    {
                        // Award 7500 cashback 
                        await _customerRepository.MarkCashbackAwardedAsync(customer.CustomerId, currentYear, currentMonth);
                    }
                }
            }
            else if (customer.Type == CustomerType.Retail)
            {
                await _customerRepository.IncrementQualifyingTransferCountAsync(customer.CustomerId, currentYear, currentMonth);
                int ptCount = await _customerRepository.GetQualifyingTransferCountThisMonthAsync(customer.CustomerId, currentYear, currentMonth);

                if (ptCount > 7)
                {
                    bool airtimeAwarded = await _customerRepository.HasCustomerReceivedAirtimeThisMonthAsync(customer.CustomerId, currentYear, currentMonth);
                    if (!airtimeAwarded)
                    {
                        await _customerRepository.MarkAirtimeAwardedAsync(customer.CustomerId, currentYear, currentMonth);
                        // Award 1500 airtime
                    }
                }
            }
        }

        return pointsEarned;
    }
}

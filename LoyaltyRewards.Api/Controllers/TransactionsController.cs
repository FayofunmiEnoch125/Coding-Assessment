using LoyaltyRewards.Application.DTOs;
using LoyaltyRewards.Application.Interfaces;
using LoyaltyRewards.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyRewards.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly ITransactionRepository _transactionRepository;

    public TransactionsController(ITransactionService transactionService, ITransactionRepository transactionRepository)
    {
        _transactionService = transactionService;
        _transactionRepository = transactionRepository;
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
    {
        var result = await _transactionService.TransferAsync(request);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("airtime")]
    public async Task<IActionResult> AirtimePurchase([FromBody] AirtimeRequest request)
    {
        var result = await _transactionService.AirtimePurchaseAsync(request);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("{accountNumber}")]
    public async Task<IActionResult> GetTransactionsByAccount(string accountNumber)
    {
        var transactions = await _transactionRepository.GetTransactionsByAccountNumberAsync(accountNumber);
        return Ok(transactions);
    }
}

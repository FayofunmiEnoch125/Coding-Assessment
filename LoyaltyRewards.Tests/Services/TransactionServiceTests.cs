using LoyaltyRewards.Application.DTOs;
using LoyaltyRewards.Application.Services;
using LoyaltyRewards.Core.Entities;
using LoyaltyRewards.Core.Enums;
using LoyaltyRewards.Core.Interfaces;
using Moq;
using Xunit;

namespace LoyaltyRewards.Tests.Services;

public class TransactionServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepoMock;
    private readonly Mock<IAccountRepository> _accountRepoMock;
    private readonly Mock<ITransactionRepository> _transactionRepoMock;
    private readonly TransactionService _sut;

    public TransactionServiceTests()
    {
        _customerRepoMock = new Mock<ICustomerRepository>();
        _accountRepoMock = new Mock<IAccountRepository>();
        _transactionRepoMock = new Mock<ITransactionRepository>();
        _sut = new TransactionService(_customerRepoMock.Object, _accountRepoMock.Object, _transactionRepoMock.Object);
    }

    [Fact]
    public async Task TransferAsync_Corporate_AmountAbove120k_Earns3Points()
    {
        // Arrange
        var req = new TransferRequest { SourceAccount = "111", DestinationAccount = "222", Amount = 130000 };
        var srcAcc = new Account { AccountNumber = "111", CustomerId = 1, AccountBalance = 200000 };
        var destAcc = new Account { AccountNumber = "222", CustomerId = 2, AccountBalance = 0 };
        var customer = new Customer { CustomerId = 1, CustomerTypeString = "BUSINESS", DateCreated = DateTime.UtcNow };

        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync("111")).ReturnsAsync(srcAcc);
        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync("222")).ReturnsAsync(destAcc);
        _customerRepoMock.Setup(r => r.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

        // Act
        var result = await _sut.TransferAsync(req);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.PointsEarned);
        _customerRepoMock.Verify(r => r.AddMonthlyPointsAsync(1, It.IsAny<int>(), It.IsAny<int>(), 3), Times.Once);
    }

    [Fact]
    public async Task TransferAsync_Corporate_AmountBelow120k_Earns0Points()
    {
        // Arrange
        var req = new TransferRequest { SourceAccount = "111", DestinationAccount = "222", Amount = 100000 };
        var srcAcc = new Account { AccountNumber = "111", CustomerId = 1, AccountBalance = 200000 };
        var destAcc = new Account { AccountNumber = "222", CustomerId = 2, AccountBalance = 0 };
        var customer = new Customer { CustomerId = 1, CustomerTypeString = "BUSINESS", DateCreated = DateTime.UtcNow };

        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync("111")).ReturnsAsync(srcAcc);
        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync("222")).ReturnsAsync(destAcc);
        _customerRepoMock.Setup(r => r.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

        // Act
        var result = await _sut.TransferAsync(req);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.PointsEarned);
        _customerRepoMock.Verify(r => r.AddMonthlyPointsAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task TransferAsync_Retail_AmountAbove25k_Earns2Points()
    {
        var req = new TransferRequest { SourceAccount = "111", DestinationAccount = "222", Amount = 26000 };
        var srcAcc = new Account { AccountNumber = "111", CustomerId = 1, AccountBalance = 100000 };
        var destAcc = new Account { AccountNumber = "222", CustomerId = 2, AccountBalance = 0 };
        var customer = new Customer { CustomerId = 1, CustomerTypeString = "RETAIL", DateCreated = DateTime.UtcNow };

        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync(111.ToString())).ReturnsAsync(srcAcc);
        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync(222.ToString())).ReturnsAsync(destAcc);
        _customerRepoMock.Setup(r => r.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

        var result = await _sut.TransferAsync(req);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.PointsEarned);
    }

    [Fact]
    public async Task AirtimePurchaseAsync_Earns0Points_And_Succeeds()
    {
        var req = new AirtimeRequest { SourceAccount = "111", Amount = 1000, NetworkProvider = "MTN", PhoneNumber = "080123" };
        var srcAcc = new Account { AccountNumber = "111", CustomerId = 1, AccountBalance = 5000 };

        _accountRepoMock.Setup(r => r.GetAccountByNumberAsync("111")).ReturnsAsync(srcAcc);

        var result = await _sut.AirtimePurchaseAsync(req);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.PointsEarned);
        _transactionRepoMock.Verify(r => r.CreateTransactionAsync(It.Is<Transaction>(t => t.TransactionTypeString == "AirtimePurchase")), Times.Once);
    }
}

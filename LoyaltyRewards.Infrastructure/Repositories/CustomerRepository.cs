using System.Data;
using Dapper;
using LoyaltyRewards.Core.Entities;
using LoyaltyRewards.Core.Interfaces;
using LoyaltyRewards.Infrastructure.Data;

namespace LoyaltyRewards.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CustomerRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Customer?> GetCustomerByIdAsync(long customerId)
    {
        using var connection = _connectionFactory.CreateConnection();
        string sql = "SELECT CustomerId, CustomerName, CustomerType AS CustomerTypeString, DateCreated FROM CustomerData WHERE CustomerId = @Id";
        return await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { Id = customerId });
    }

    private async Task EnsureTrackingRecordExistsAsync(IDbConnection connection, long customerId, int year, int month)
    {
        string sql = @"
            IF NOT EXISTS (SELECT 1 FROM CustomerMonthlyRewardTracking WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month)
            BEGIN
                INSERT INTO CustomerMonthlyRewardTracking (CustomerId, Year, Month) VALUES (@CustomerId, @Year, @Month)
            END";
        await connection.ExecuteAsync(sql, new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task<bool> HasCustomerReceivedCashbackThisMonthAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        return await connection.ExecuteScalarAsync<bool>(
            "SELECT CashbackAwarded FROM CustomerMonthlyRewardTracking WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task MarkCashbackAwardedAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        await connection.ExecuteAsync(
            "UPDATE CustomerMonthlyRewardTracking SET CashbackAwarded = 1 WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task<bool> HasCustomerReceivedAirtimeThisMonthAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        return await connection.ExecuteScalarAsync<bool>(
            "SELECT AirtimeAwarded FROM CustomerMonthlyRewardTracking WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task MarkAirtimeAwardedAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        await connection.ExecuteAsync(
            "UPDATE CustomerMonthlyRewardTracking SET AirtimeAwarded = 1 WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task<int> GetQualifyingTransferCountThisMonthAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        return await connection.ExecuteScalarAsync<int>(
            "SELECT QualifyingTransferCount FROM CustomerMonthlyRewardTracking WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task IncrementQualifyingTransferCountAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        await connection.ExecuteAsync(
            "UPDATE CustomerMonthlyRewardTracking SET QualifyingTransferCount = QualifyingTransferCount + 1 WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task<int> GetMonthlyPointsAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        return await connection.ExecuteScalarAsync<int>(
            "SELECT PointsAccumulated FROM CustomerMonthlyRewardTracking WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task AddMonthlyPointsAsync(long customerId, int year, int month, int points)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        await connection.ExecuteAsync(
            "UPDATE CustomerMonthlyRewardTracking SET PointsAccumulated = PointsAccumulated + @Points WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month, Points = points });
    }

    public async Task<int> GetTenureMultiplierTransfersThisMonthAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        return await connection.ExecuteScalarAsync<int>(
            "SELECT TenureMultiplierTransfers FROM CustomerMonthlyRewardTracking WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }

    public async Task IncrementTenureMultiplierTransfersAsync(long customerId, int year, int month)
    {
        using var connection = _connectionFactory.CreateConnection();
        await EnsureTrackingRecordExistsAsync(connection, customerId, year, month);
        await connection.ExecuteAsync(
            "UPDATE CustomerMonthlyRewardTracking SET TenureMultiplierTransfers = TenureMultiplierTransfers + 1 WHERE CustomerId = @CustomerId AND Year = @Year AND Month = @Month",
            new { CustomerId = customerId, Year = year, Month = month });
    }
}

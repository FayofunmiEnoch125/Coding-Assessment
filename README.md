# Loyalty Rewards API

This is a .NET 8 RESTful API for a Loyalty Rewards Program, implementing Clean Architecture.

## Architecture & Principles
- **Clean Architecture**: Divided into Core, Application, Infrastructure, and Api layers. No CQRS is used, relying instead on clean modular separation.
- **SOLID & DRY**: Interfaces segregate responsibilities. Repositories manage database access.
- **Dapper**: High-performance micro-ORM used for data persistence.

## Extra Credit Features
- **Idempotency**: Implemented via global `IdempotencyMiddleware` using the `Idempotency-Key` header and tracking state in an `IdempotencyKeys` table.
- **Auditing/Tracking**: A `CustomerMonthlyRewardTracking` table accumulates points and rewards state without modifying the core transaction semantics beyond `PointsEarned`.

## Running Locally

1. **Database Setup**:
   The project requires the standard `Schema.sql` and `Data.sql` provided in the assessment. Also, run the added `SchemaExtensions.sql` to apply necessary idempotency and reward extension tables.

2. **Configuration**:
   In `appsettings.json`, set the `DefaultConnection` string to point to your LocalDB instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DotnetPracticalInterviewAssessment;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Running**:
   - Run `dotnet build`
   - Run `dotnet run --project LoyaltyRewards.Api`
   - Access Swagger at `https://localhost:port/swagger` to test the endpoints.

## API Endpoints
- `POST /api/transactions/transfer`
- `POST /api/transactions/airtime`
- `GET /api/transactions/{accountNumber}`

## Testing
Unit tests using Moq and xUnit are available in the `LoyaltyRewards.Tests` project. Run them using:
`dotnet test`

using LoyaltyRewards.Api.Middleware;
using LoyaltyRewards.Application.Interfaces;
using LoyaltyRewards.Application.Services;
using LoyaltyRewards.Core.Interfaces;
using LoyaltyRewards.Infrastructure.Data;
using LoyaltyRewards.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IDbConnectionFactory, SqlDbConnectionFactory>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IIdempotencyRepository, IdempotencyRepository>();

builder.Services.AddScoped<ITransactionService, TransactionService>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
// app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<IdempotencyMiddleware>(); 

app.MapControllers();

app.Run();

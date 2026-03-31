using System.Text;
using System.Text.Json;
using LoyaltyRewards.Core.Interfaces;

namespace LoyaltyRewards.Api.Middleware;

public class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;
    private const string IdempotencyHeader = "Idempotency-Key";

    public IdempotencyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IIdempotencyRepository idempotencyRepository)
    {
        if (!context.Request.Headers.TryGetValue(IdempotencyHeader, out var idempotencyKeyValues))
        {
            await _next(context);
            return;
        }

        var keyString = idempotencyKeyValues.ToString();
        if (!Guid.TryParse(keyString, out var key))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Invalid Idempotency-Key format.");
            return;
        }

        bool hasKey = await idempotencyRepository.HasKeyAsync(key);
        if (hasKey)
        {
            var cachedResponse = await idempotencyRepository.GetResponseAsync(key);
            context.Response.StatusCode = StatusCodes.Status200OK; 
            context.Response.ContentType = "application/json";
            if (cachedResponse != null)
                await context.Response.WriteAsync(cachedResponse);
            return;
        }

        //response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
        {
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var text = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            
            await idempotencyRepository.SaveKeyAsync(key, context.Response.StatusCode, text);
        }

        await responseBody.CopyToAsync(originalBodyStream);
    }
}

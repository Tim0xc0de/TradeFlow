using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using TradeFlow.MarketDataService.Models;
using TradeFlow.MarketDataService.Services;
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<AlphaVantageService>();

var app = builder.Build();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapGet("/quotes/{symbol}", async (
    string symbol,
    [FromServices] IMemoryCache cache,
    [FromServices] AlphaVantageService alphaVantage) =>
{
    var key = $"quote:{symbol.ToUpper()}";

    if (!cache.TryGetValue(key, out StockQuote? quote))
    {
        quote = await alphaVantage.GetQuoteAsync(symbol);
        if (quote is null) return Results.NotFound($"Symbol '{symbol}' nicht gefunden.");
        cache.Set(key, quote, TimeSpan.FromSeconds(60));
    }

    return Results.Ok(quote);
});

app.MapGet("/quotes/{symbol}/history", async (
    string symbol,
    [FromServices] IMemoryCache cache,
    [FromServices] AlphaVantageService alphaVantage,
    int days = 30) =>
{
    var key = $"history:{symbol.ToUpper()}:{days}";

    if (!cache.TryGetValue(key, out StockHistory? history))
    {
        history = await alphaVantage.GetHistoryAsync(symbol, days);
        if (history is null) return Results.NotFound($"Symbol '{symbol}' nicht gefunden.");
        cache.Set(key, history, TimeSpan.FromMinutes(15));
    }

    return Results.Ok(history);
});

app.MapGet("/quotes", async (
    [FromQuery] string symbols,
    [FromServices] IMemoryCache cache,
    [FromServices] AlphaVantageService alphaVantage) =>
{
    var symbolList = symbols.Split(',')
        .Select(s => s.Trim().ToUpper())
        .Where(s => !string.IsNullOrEmpty(s))
        .ToList();

    var results = new List<StockQuote>();

    foreach (var symbol in symbolList)
    {
        var key = $"quote:{symbol}";
        if (!cache.TryGetValue(key, out StockQuote? quote))
        {
            quote = await alphaVantage.GetQuoteAsync(symbol);
            if (quote is not null)
            {
                cache.Set(key, quote, TimeSpan.FromSeconds(60));
                await Task.Delay(1000); // 1 Sekunde zwischen Requests
            }
        }

        if (quote is not null)
            results.Add(quote);
    }

    return Results.Ok(results);
});

app.Run();

app.UseHttpsRedirection();


app.Run();
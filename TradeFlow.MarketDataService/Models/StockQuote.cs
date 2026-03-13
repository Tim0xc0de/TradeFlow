namespace TradeFlow.MarketDataService.Models;

public record StockQuote(
    string Symbol,
    string CompanyName,
    decimal Price,
    decimal ChangePercent,
    long Volume,
    DateTime Timestamp
);
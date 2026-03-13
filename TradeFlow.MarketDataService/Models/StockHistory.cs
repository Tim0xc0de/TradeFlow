namespace TradeFlow.MarketDataService.Models;

public record StockHistory(
    string Symbol,
    string Interval,
    string Range,
    List<HistoryPoint> Points
);

public record HistoryPoint(
    DateTime Timestamp,
    decimal Open,
    decimal High,
    decimal Low,
    decimal Close,
    long Volume
);
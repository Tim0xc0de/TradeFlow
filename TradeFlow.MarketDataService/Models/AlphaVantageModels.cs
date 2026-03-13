using System.Text.Json.Serialization;

namespace TradeFlow.MarketDataService.Services;

public record AlphaVantageQuoteResponse(
    [property: JsonPropertyName("Global Quote")] AlphaVantageGlobalQuote? GlobalQuote
);

public record AlphaVantageGlobalQuote(
    [property: JsonPropertyName("01. symbol")] string Symbol,
    [property: JsonPropertyName("02. open")] string Open,
    [property: JsonPropertyName("03. high")] string High,
    [property: JsonPropertyName("04. low")] string Low,
    [property: JsonPropertyName("05. price")] string Price,
    [property: JsonPropertyName("06. volume")] string Volume,
    [property: JsonPropertyName("07. latest trading day")] string LatestTradingDay,
    [property: JsonPropertyName("08. previous close")] string PreviousClose,
    [property: JsonPropertyName("09. change")] string Change,
    [property: JsonPropertyName("10. change percent")] string ChangePercent
);
public record AlphaVantageTimeSeriesResponse(
    [property: JsonPropertyName("Time Series (Daily)")]
    Dictionary<string, AlphaVantageDailyPoint>? TimeSeries
);

public record AlphaVantageDailyPoint(
    [property: JsonPropertyName("1. open")] string Open,
    [property: JsonPropertyName("2. high")] string High,
    [property: JsonPropertyName("3. low")] string Low,
    [property: JsonPropertyName("4. close")] string Close,
    [property: JsonPropertyName("5. volume")] string Volume
);
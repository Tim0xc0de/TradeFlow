using System.Text.Json.Serialization;

namespace TradeFlow.MarketDataService.Services;

public record YahooResponse(
    [property: JsonPropertyName("chart")] YahooChart? Chart
);
public record YahooChart(
    [property: JsonPropertyName("result")] YahooResult[]? Result
);
public record YahooResult(
    [property: JsonPropertyName("meta")] YahooMeta? Meta
);
public record YahooMeta(
    [property: JsonPropertyName("symbol")] string Symbol,
    [property: JsonPropertyName("shortName")] string? ShortName,
    [property: JsonPropertyName("regularMarketPrice")] decimal RegularMarketPrice,
    [property: JsonPropertyName("regularMarketVolume")] long RegularMarketVolume,
    [property: JsonPropertyName("regularMarketTime")] long RegularMarketTime,
    [property: JsonPropertyName("chartPreviousClose")] decimal ChartPreviousClose
);
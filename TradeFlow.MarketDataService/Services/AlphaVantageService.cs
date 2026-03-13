using System.Globalization;
using TradeFlow.MarketDataService.Models;
using System.Globalization;

namespace TradeFlow.MarketDataService.Services;

public class AlphaVantageService(HttpClient httpClient, IConfiguration config)
{
    private readonly string _apiKey = config["AlphaVantage:ApiKey"]!;

    public async Task<StockQuote?> GetQuoteAsync(string symbol)
    {
        var url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_apiKey}";

        var response = await httpClient.GetFromJsonAsync<AlphaVantageQuoteResponse>(url);
        var q = response?.GlobalQuote;
        if (q is null) return null;

        return new StockQuote(
            Symbol: q.Symbol,
            CompanyName: symbol.ToUpper(),
            Price: decimal.Parse(q.Price, CultureInfo.InvariantCulture),
            ChangePercent: decimal.Parse(q.ChangePercent.Replace("%", "").Trim(), CultureInfo.InvariantCulture),
            Volume: long.Parse(q.Volume, CultureInfo.InvariantCulture),
            Timestamp: DateTime.Parse(q.LatestTradingDay, CultureInfo.InvariantCulture)
    );
    }

    public async Task<StockHistory?> GetHistoryAsync(string symbol, int days = 30)
    {
        var url = $"https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol={symbol}&apikey={_apiKey}";

        var response = await httpClient.GetFromJsonAsync<AlphaVantageTimeSeriesResponse>(url);
        if (response?.TimeSeries is null) return null;

        var points = response.TimeSeries
            .Take(days)
            .Select(kvp => new HistoryPoint(
                Timestamp: DateTime.Parse(kvp.Key, CultureInfo.InvariantCulture),
                Open: decimal.Parse(kvp.Value.Open, CultureInfo.InvariantCulture),
                High: decimal.Parse(kvp.Value.High, CultureInfo.InvariantCulture),
                Low: decimal.Parse(kvp.Value.Low, CultureInfo.InvariantCulture),
                Close: decimal.Parse(kvp.Value.Close, CultureInfo.InvariantCulture),
                Volume: long.Parse(kvp.Value.Volume, CultureInfo.InvariantCulture)
            ))
            .OrderBy(p => p.Timestamp)
            .ToList();

        return new StockHistory(symbol.ToUpper(), "1d", $"{days}d", points);
    }
}
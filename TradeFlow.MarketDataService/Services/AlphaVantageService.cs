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
}
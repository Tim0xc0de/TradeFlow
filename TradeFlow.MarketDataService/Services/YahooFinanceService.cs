using TradeFlow.MarketDataService.Models;

namespace TradeFlow.MarketDataService.Services;

public class YahooFinanceService(HttpClient httpClient)
{
        public async Task<StockQuote?> GetQuoteAsync(string symbol)
        {
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            request.Headers.Add("Accept", "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<YahooResponse>();
            var meta = result?.Chart?.Result?[0]?.Meta;
            if (meta is null) return null;

            var changePercent = meta.ChartPreviousClose > 0
                ? Math.Round((meta.RegularMarketPrice - meta.ChartPreviousClose) / meta.ChartPreviousClose * 100, 2)
                : 0;

            return new StockQuote(
                Symbol: meta.Symbol,
                CompanyName: meta.ShortName ?? symbol,
                Price: meta.RegularMarketPrice,
                ChangePercent: changePercent,
                Volume: meta.RegularMarketVolume,
                Timestamp: DateTimeOffset.FromUnixTimeSeconds(meta.RegularMarketTime).UtcDateTime
            );
        }   
}
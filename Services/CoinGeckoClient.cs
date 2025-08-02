using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CryptoPredictor.Services
{
    public class CoinGeckoClient
    {
        private readonly HttpClient _httpClient;

        public CoinGeckoClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.coingecko.com/api/v3/")
            };
            _httpClient.DefaultRequestHeaders.Add("x-cg-free-api-key", "CG-bFzb87uS2vqvtFG7icMkFYNF");
        }

        public async Task<Dictionary<string, decimal>> GetCurrentPricesAsync(List<string> cryptoIds)
        {
            var idsParam = string.Join(",", cryptoIds);
            var url = $"simple/price?ids={idsParam}&vs_currencies=eur";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, decimal>>>(content);

            var prices = new Dictionary<string, decimal>();
            foreach (var kvp in result)
            {
                if (kvp.Value.TryGetValue("eur", out decimal price))
                    prices[kvp.Key] = price;
            }
            return prices;
        }

        public async Task<List<(DateTime Date, decimal Price)>> GetMarketChartAsync(string coinId, int days = 30)
        {
            var url = $"coins/{coinId}/market_chart?vs_currency=eur&days={days}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);

            var pricesList = new List<(DateTime, decimal)>();
            foreach (var item in doc.RootElement.GetProperty("prices").EnumerateArray())
            {
                long unixMs = item[0].GetInt64();
                decimal price = item[1].GetDecimal();
                var date = DateTimeOffset.FromUnixTimeMilliseconds(unixMs).DateTime.Date;
                pricesList.Add((date, price));
            }

            return pricesList;
        }
    }
}

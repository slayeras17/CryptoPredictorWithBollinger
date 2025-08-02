using CryptoPredictor.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Services
{
    public static class CoinGeckoService
    {
        public static async Task<List<CryptoPrice>> GetCryptoPrices(string symbol)
        {
            using var client = new HttpClient();
            var days = 70;
            var url = $"https://api.coingecko.com/api/v3/coins/{symbol}/market_chart?vs_currency=usd&days={days}&interval=daily";
          //  var url = $"https://api.coingecko.com/api/v3/simple/price?ids=bitcoin,ethereum,cardano&vs_currencies=usd";

            try
            {
                var response = await client.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();

                var result = JsonConvert.DeserializeObject<CoinGeckoResponse>(json);
                var prices = new List<CryptoPrice>();

                foreach (var item in result.Prices)
                {
                    var timestamp = item[0];
                    var price = item[1];
                    var date = DateTimeOffset.FromUnixTimeMilliseconds((long)timestamp).Date;

                    prices.Add(new CryptoPrice
                    {
                        Date = date,
                        Price = (float)price
                    });
                }

                return prices;
            }
            catch
            {
                Console.WriteLine($" Error during fetching data for : {symbol}");
                return new List<CryptoPrice>();
            }
        }
    }
}

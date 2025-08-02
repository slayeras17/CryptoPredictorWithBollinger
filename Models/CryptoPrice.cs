using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Models
{
    public class CryptoPrice
    {
        public DateTime Date { get; set; }
        public float Price { get; set; }
    }

    public class CoinGeckoResponse
    {
        [JsonProperty("prices")]
        public List<List<double>> Prices { get; set; }
    }
}

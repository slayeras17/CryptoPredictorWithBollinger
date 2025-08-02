using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Trading
{
    public class BollingerBand
    {
        public double Middle { get; set; }
        public double Upper { get; set; }
        public double Lower { get; set; }
    }

    public static class TechnicalIndicators
    {
        public static BollingerBand CalculateBollingerBands(List<double> prices, int period = 20, double k = 2)
        {
            if (prices.Count < period)
                throw new ArgumentException("Not enough data for Bollinger Bands");

            var recent = prices.Skip(prices.Count - period).ToList();
            double sma = recent.Average();
            double stdDev = Math.Sqrt(recent.Sum(p => Math.Pow(p - sma, 2)) / period);

            return new BollingerBand
            {
                Middle = sma,
                Upper = sma + k * stdDev,
                Lower = sma - k * stdDev
            };
        }
    }

}

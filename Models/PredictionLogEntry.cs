using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Models
{
    public class PredictionLogEntry
    {
        public DateTime TimestampUtc { get; set; }
        public string Symbol { get; set; }
        public float ActualPrice { get; set; }
        public float PredictedPrice { get; set; }
        public double PercentChange { get; set; }
        public float DayAfterTomorrowPrice { get; set; }
        public double DayAfterTomorrowPercentChange { get; set; }
        public double Volatility { get; set; }
        public double RiskAdjustedReturn { get; set; }
        public string Action { get; set; } // BUY / SELL / HOLD

        public double PortfolioValue { get; set; }

        public double RMSE { get; set; }
        public double R2 { get; set; }
        public double BollingerMiddle { get; set; }
        public double BollingerUpper { get; set; }
        public double BollingerLower { get; set; }
    }

}

using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Models
{
    /*
    public class CryptoData
    {
        [LoadColumn(0)]
        public float DayOfYear;

        [LoadColumn(1), ColumnName("Label")]
        public float Price;
    }
    */

    public class CryptoData
    {
        [LoadColumn(0)]
        public float DayOfYear;

        [LoadColumn(1)]
        public float Volatility;

        [LoadColumn(2)]
        public float DailyPercentageChange;

        [LoadColumn(3), ColumnName("Label")]
        public float Price;
    }

    public class CryptoPrediction
    {
        [ColumnName("Score")]
        public float PredictedPrice;
    }



}

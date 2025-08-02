using CryptoPredictor.Models;
using CryptoPredictor.Trading;
using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Services
{
    public static class MLModelService
    {

        public static PredictionResult PredictNextPrices(List<(DateTime Date, decimal Price)> prices)
        {

            var mlContext = new MLContext(seed: 42);  // Σταθερότητα στο training

            // Prepare Training Data
            var data = PrepareTrainingData(prices);
            var trainData = mlContext.Data.LoadFromEnumerable(data);

            var pipeline = mlContext.Transforms
                .Concatenate("Features", nameof(CryptoData.DayOfYear),
                                          nameof(CryptoData.Volatility),
                                          nameof(CryptoData.DailyPercentageChange))
                .Append(mlContext.Regression.Trainers.FastTree());

            // 🔁 Cross-validation (5-fold)
            var cvResults = mlContext.Regression.CrossValidate(data: trainData,
                                                               estimator: pipeline,
                                                               numberOfFolds: 5,
                                                               labelColumnName: "Label");

            float avgR2 = (float)cvResults.Average(f => f.Metrics.RSquared);
            float avgRMSE = (float)cvResults.Average(f => f.Metrics.RootMeanSquaredError);

            Console.WriteLine($" Cross-Validation Metrics (5-fold):");
            Console.WriteLine($"   - Avg RMSE: {avgRMSE:F4}");
            Console.WriteLine($"   - Avg R²  : {avgR2:F4}");

            // Μπορούμε τώρα να εκπαιδεύσουμε με όλα τα δεδομένα
            var model = pipeline.Fit(trainData);


            var predictionEngine = mlContext.Model.CreatePredictionEngine<CryptoData, CryptoPrediction>(model);

            float lastPrice = (float)prices[^1].Price;
            float prevPrice = (float)prices[^2].Price;
            float todayVolatility = Math.Abs(lastPrice - prevPrice);
            float todayPctChange = ((lastPrice - prevPrice) / prevPrice) * 100f;

            // ---- Πρόβλεψη για αύριο ----
            var tomorrowInput = new CryptoData
            {
                DayOfYear = DateTime.Today.AddDays(1).DayOfYear,
                Volatility = todayVolatility,
                DailyPercentageChange = todayPctChange
            };

            var tomorrowPrediction = predictionEngine.Predict(tomorrowInput);

            // ---- Πρόβλεψη για μεθαύριο ----
            float tomorrowVolatility = Math.Abs(tomorrowPrediction.PredictedPrice - lastPrice);
            float tomorrowPctChange = ((tomorrowPrediction.PredictedPrice - lastPrice) / lastPrice) * 100f;

            var dayAfterTomorrowInput = new CryptoData
            {
                DayOfYear = DateTime.Today.AddDays(2).DayOfYear,
                Volatility = tomorrowVolatility,
                DailyPercentageChange = tomorrowPctChange
            };

            var dayAfterTomorrowPrediction = predictionEngine.Predict(dayAfterTomorrowInput);

            return new PredictionResult
            {
                TodayPrice = lastPrice,
                TomorrowPrice = tomorrowPrediction.PredictedPrice,
                DayAfterTomorrowPrice = dayAfterTomorrowPrediction.PredictedPrice,
                AvgRMSE = avgRMSE,
                AvgR2 = avgR2,
                TodayVolatility = todayVolatility
            };
        }

        public static List<CryptoData> PrepareTrainingData(List<(DateTime Date, decimal Price)> prices)
        {
            var data = new List<CryptoData>();
            for (int i = 1; i < prices.Count; i++)
            {
                var today = prices[i];
                var yesterday = prices[i - 1];

                var dailyChange = (float)((today.Price - yesterday.Price) / yesterday.Price * 100);
                var volatility = (float)Math.Abs(dailyChange);

                data.Add(new CryptoData
                {
                    DayOfYear = today.Date.DayOfYear,
                    Volatility = volatility,
                    DailyPercentageChange = dailyChange,
                    Price = (float)today.Price
                });
            }
            return data;
        }

        public static float ComputeRiskAdjustedReturn(List<(DateTime Date, decimal Price)> prices)
        {
            var returns = new List<float>();

            for (int i = 1; i < prices.Count; i++)
            {
                float today = (float)prices[i].Price;
                float yesterday = (float)prices[i - 1].Price;
                float dailyReturn = (today - yesterday) / yesterday;

                returns.Add(dailyReturn);
            }

            float meanReturn = returns.Average();
            float stdDev = (float)Math.Sqrt(returns.Select(r => Math.Pow(r - meanReturn, 2)).Average());

            if (stdDev == 0) return 0;
            return meanReturn / stdDev;
        }

        public static string GenerateSmartSignal(decimal predictedPrice, decimal actualPrice, BollingerBand bands, double volatility, double volatilityThreshold = 0.01)
        {
            bool isVolatile = volatility >= volatilityThreshold;

            if (!isVolatile)
                return "HOLD";

            if (predictedPrice < (decimal)bands.Lower)
                return "BUY";

            if (predictedPrice > (decimal)bands.Upper)
                return "SELL";

            return "HOLD";

            /*
            double percentDiff = (double)(predictedPrice - actualPrice) / (double)actualPrice;

            if (Math.Abs(percentDiff) < 0.02) // < 2%
                return "HOLD";

            */
        }

    }
}

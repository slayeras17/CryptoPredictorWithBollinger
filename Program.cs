using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.ML;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using CryptoPredictor.Models;
using CryptoPredictor.Services;
using CryptoPredictor.Trading;
using System.Linq;

namespace CryptoPredictor
{

    class Program
    {
        static async Task Main(string[] args)
        {
            var client = new CoinGeckoClient();

            // Ποια cryptos σε ενδιαφέρουν
            var cryptoIds = new List<string> { /*"bitcoin", "ethereum",*/ "cardano", "solana", "sei-network" };
            Dictionary<string, decimal> currentPrices = await client.GetCurrentPricesAsync(cryptoIds);

            foreach (var crypto in cryptoIds)
            {
                Console.WriteLine($"\n Processing : {crypto}");
                // var prices = await CoinGeckoService.GetCryptoPrices(crypto);

                // Ιστορικά δεδομένα για training
                var prices = await client.GetMarketChartAsync(crypto, 31);

                if (prices.Count < 20)
                {
                    Console.WriteLine(" Dont have enough data.");
                    continue;
                }

                // Υπολόγισε προβλεπόμενη τιμή (από ML)
                var prediction = MLModelService.PredictNextPrices(prices);
                var today = DateTime.Today.ToString("dd/MM/yyyy");
                var tomorrow = DateTime.Today.AddDays(1).ToString("dd/MM/yyyy");
                var dayAfter = DateTime.Today.AddDays(2).ToString("dd/MM/yyyy");

                // Εικονικό πορτοφόλι
                float eurtBalance = 1000f;
                float cryptoBalance = 0f;
                float lastBuyPrice = 0f;
                float cumulativeProfit = 0f;

                float riskAdjusted = MLModelService.ComputeRiskAdjustedReturn(prices);
                float tomorrowPctChange = ((prediction.TomorrowPrice - prediction.TodayPrice) / prediction.TodayPrice) * 100f;
                float dayAfterPctChange = ((prediction.DayAfterTomorrowPrice - prediction.TomorrowPrice) / prediction.TomorrowPrice) * 100f;


                #region Paper trading Logic
                /*
                                // Σήμα
                                string signal = "HOLD";
                                if (tomorrowPctChange > 1.0f) signal = "BUY";
                                else if (tomorrowPctChange < -1.0f) signal = "SELL";

                                // Paper trading λογική
                                var wallet = new PaperWalletManager(1000m);

                                // Προβλέπεις αύξηση; Κάνε BUY
                                if (signal == "BUY")
                                    wallet.Buy(crypto, (decimal)prediction.TodayPrice, DateTime.Today);

                                // Προβλέπεις πτώση; Κάνε SELL
                                if (signal == "SELL")
                                    wallet.Sell(crypto, (decimal)prediction.TodayPrice, DateTime.Today);

                                // Έλεγξε stop-loss καθημερινά
                                wallet.CheckStopLoss(crypto, (decimal)prediction.TodayPrice, DateTime.Today);

                                // Τρέχουσα συνολική αξία
                                decimal totalPortfolioValue = wallet.GetTotalPortfolioValue(currentPrices);
                                Console.WriteLine($" Portfolio Value: {totalPortfolioValue:F2} USD");

                                float finalBalance = eurtBalance + (cryptoBalance * lastBuyPrice);
                                float netProfit = finalBalance - 1000;

                                */
                #endregion

                //Console.WriteLine("\n === RESULTS ===");
                //Console.WriteLine($" Final Balance: {finalBalance:F2} USDT");
                //Console.WriteLine($" Net Profit: {netProfit:+0.00;-0.00} USD");
                //Console.WriteLine($" Return: {(netProfit / 1000 * 100):+0.00;-0.00}%");

                Console.WriteLine($" Risk-Adjusted Return: {riskAdjusted:F4}");
                Console.WriteLine($" Price {today} ({crypto}): {prediction.TodayPrice:F2} EUR");
                Console.WriteLine($" Price prediction for {tomorrow}: {prediction.TomorrowPrice:F2} EUR,  {tomorrowPctChange:F2}%");
                Console.WriteLine($" Price prediction for {dayAfter}: {prediction.DayAfterTomorrowPrice:F2} EUR,  {dayAfterPctChange:F2}%");


                var priceSeries = prices.Select(p => (double)p.Price).ToList();
                var bands = TechnicalIndicators.CalculateBollingerBands(priceSeries);

                string action = MLModelService.GenerateSmartSignal(
                    predictedPrice: (decimal)prediction.TomorrowPrice,
                    actualPrice: (decimal)prediction.TodayPrice,
                    bands: bands,
                    volatility: prediction.TodayVolatility, // υπολογισμένο από το model
                    volatilityThreshold: 0.01 // π.χ. 1% ελάχιστη ημερήσια μεταβλητότητα
                );

                Console.WriteLine($" Action: {action}");
                Console.WriteLine($" BollingerUpper: {bands.Upper:F4}");
                Console.WriteLine($" BollingerMiddle: {bands.Middle:F4}");
                Console.WriteLine($" BollingerLower: {bands.Lower:F4}");

                var logEntry = new PredictionLogEntry
                {
                    TimestampUtc = DateTime.UtcNow,
                    Symbol = crypto,
                    ActualPrice = prediction.TodayPrice,
                    PredictedPrice = prediction.TomorrowPrice,
                    PercentChange = tomorrowPctChange,
                    DayAfterTomorrowPrice = prediction.DayAfterTomorrowPrice,
                    DayAfterTomorrowPercentChange = dayAfterPctChange,
                    Volatility = prediction.TodayVolatility,
                    RiskAdjustedReturn = riskAdjusted,
                    Action = action, // "BUY", "SELL", or "HOLD"
                  //  PortfolioValue = (double)totalPortfolioValue,
                    RMSE = prediction.AvgRMSE,
                    R2 = prediction.AvgR2,
                    BollingerMiddle = bands.Middle,
                    BollingerUpper = bands.Upper,
                    BollingerLower = bands.Lower
                };

                PredictionLogger.LogPrediction(logEntry);

            }
        }

    }
}

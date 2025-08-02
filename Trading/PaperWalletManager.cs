using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Trading
{
    public class Trade
    {
        public string Symbol { get; set; }
        public string Action { get; set; } // BUY or SELL
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Fee { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class Holding
    {
        public decimal Quantity { get; set; }
        public decimal AvgBuyPrice { get; set; }
    }

    public class PaperWalletManager
    {
        public decimal BalanceUSD { get; private set; }
        public decimal FeeRate { get; set; } = 0.001m; // 0.1%
        public decimal PositionSizePercent { get; set; } = 0.2m; // 20%
        public decimal StopLossPercent { get; set; } = 0.05m; // 5%

        private readonly Dictionary<string, Holding> _portfolio = new();
        private readonly List<Trade> _tradeLog = new();

        public PaperWalletManager(decimal initialCapital = 1000)
        {
            BalanceUSD = initialCapital;
        }

        public void Buy(string symbol, decimal price, DateTime date)
        {
            decimal usdToInvest = BalanceUSD * PositionSizePercent;
            if (usdToInvest <= 0) return;

            decimal fee = usdToInvest * FeeRate;
            decimal net = usdToInvest - fee;
            decimal quantity = net / price;

            if (!_portfolio.ContainsKey(symbol))
                _portfolio[symbol] = new Holding();

            var holding = _portfolio[symbol];
            holding.AvgBuyPrice = ((holding.Quantity * holding.AvgBuyPrice) + (quantity * price)) / (holding.Quantity + quantity);
            holding.Quantity += quantity;

            BalanceUSD -= usdToInvest;

            _tradeLog.Add(new Trade
            {
                Symbol = symbol,
                Action = "BUY",
                Price = price,
                Quantity = quantity,
                Fee = fee,
                Timestamp = date
            });

            Console.WriteLine($" BUY {symbol}: {quantity:F6} @ {price:F2} | Fee: {fee:F2} | USD left: {BalanceUSD:F2}");
        }

        public void Sell(string symbol, decimal price, DateTime date)
        {
            if (!_portfolio.ContainsKey(symbol)) return;

            var holding = _portfolio[symbol];
            if (holding.Quantity <= 0) return;

            decimal gross = holding.Quantity * price;
            decimal fee = gross * FeeRate;
            decimal net = gross - fee;

            BalanceUSD += net;

            _tradeLog.Add(new Trade
            {
                Symbol = symbol,
                Action = "SELL",
                Price = price,
                Quantity = holding.Quantity,
                Fee = fee,
                Timestamp = date
            });

            Console.WriteLine($" SELL {symbol}: {holding.Quantity:F6} @ {price:F2} | Fee: {fee:F2} | USD now: {BalanceUSD:F2}");

            _portfolio[symbol] = new Holding(); // reset
        }

        public void CheckStopLoss(string symbol, decimal currentPrice, DateTime date)
        {
            if (!_portfolio.ContainsKey(symbol)) return;

            var holding = _portfolio[symbol];
            if (holding.Quantity <= 0) return;

            var lossPct = 1 - (currentPrice / holding.AvgBuyPrice);
            if (lossPct >= StopLossPercent)
            {
                Console.WriteLine($" STOP-LOSS triggered for {symbol}! Loss: {lossPct:P1}");
                Sell(symbol, currentPrice, date);
            }
        }

        public decimal GetHoldingValue(string symbol, decimal price)
        {
            return _portfolio.TryGetValue(symbol, out var h) ? h.Quantity * price : 0m;
        }

        public decimal GetTotalPortfolioValue(Dictionary<string, decimal> currentPrices)
        {
            decimal total = BalanceUSD;
            foreach (var kvp in _portfolio)
            {
                if (currentPrices.TryGetValue(kvp.Key, out var price))
                    total += kvp.Value.Quantity * price;
            }
            return total;
        }

        public IEnumerable<Trade> GetTradeLog() => _tradeLog;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using CryptoPredictor.Models;
using System.IO;

namespace CryptoPredictor.Trading
{
    public static class PredictionLogger
    {
        private static readonly string LogDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
      //  private static readonly string LogFile = Path.Combine(LogDir, "predictions_log.json");

        public static void LogPrediction(PredictionLogEntry entry)
        {
            string dateString = entry.TimestampUtc.ToString("yyyy-MM-dd");
            string logFile = Path.Combine(LogDir, $"predictions_{dateString}.json");
            Directory.CreateDirectory(LogDir);

            List<PredictionLogEntry> entries = new();

            if (File.Exists(logFile))
            {
                try
                {
                    string json = File.ReadAllText(logFile);
                    entries = JsonSerializer.Deserialize<List<PredictionLogEntry>>(json) ?? new();
                }
                catch
                {
                    // Log corrupted, overwrite it
                    entries = new();
                }
            }

            entries.Add(entry);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string updatedJson = JsonSerializer.Serialize(entries, options);
            File.WriteAllText(logFile, updatedJson);
        }
    }

}

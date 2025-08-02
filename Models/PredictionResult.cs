using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoPredictor.Models
{
    public class PredictionResult
    {
        public float TodayPrice { get; set; }
        public float TomorrowPrice { get; set; }
        public float DayAfterTomorrowPrice { get; set; }
        public float AvgRMSE { get; set; }
        public float AvgR2 { get; set; }
        public float TodayVolatility { get; set; }
        
    } 

}

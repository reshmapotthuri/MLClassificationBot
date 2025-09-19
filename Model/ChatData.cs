using Microsoft.ML.Data;

namespace NLPTextclassification.Model
{
    public class ChatData
    {
        [LoadColumn(0)]
        public float Sentiment { get; set; }

        [LoadColumn(1)]
        public string SentimentText { get; set; }
    }

    public class ChatPrediction
    {
        [ColumnName("PredictedLabel")]
        public float PredictedLabel { get; set; }  
        [ColumnName("Score")]
        public float[] Score { get; set; }
    }
    public enum TurtleIntents
    {
        BookFlight = 0,
        CancelOrder = 1,
       
    }
    public class ChartDataModel
    {
        public string Labels { get; set; }
        public float Values { get; set; }
    }

}

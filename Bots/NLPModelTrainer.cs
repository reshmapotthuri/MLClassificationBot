using Microsoft.AspNetCore.Components.Forms;
using Microsoft.ML;
using Microsoft.ML.TorchSharp;
using NLPTextclassification.Model;
using System;
using System.Collections.Generic;


namespace NLPTextclassification.Bots
{
    public static class NLPModelTrainer
    {
        private static readonly string datapath = @"D:\Reshma-Projects\SampleMLBot\NLPTextclassification\TextData.tsv";
        private static readonly string modelpath = "chatbotModel.zip";
        public static void TrainModel()
        {
            var mlContext = new MLContext();

            //Load Data
            IDataView dataView = mlContext.Data.LoadFromTextFile<ChatData>(datapath, separatorChar: '\t', hasHeader: true);

            var preview = dataView.Preview();

            //Define pipeline
            //var pipeLine = mlContext.Transforms.Conversion
            //                .MapValueToKey("Label", inputColumnName:nameof(ChatData.Sentiment))
            //                .Append(mlContext.MulticlassClassification.Trainers.TextClassification("Label", sentence1ColumnName:nameof(ChatData.SentimentText)))
            //                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var pipeLine = TextClassificationModel.BuildPipeline(mlContext);

            // ✅ Clean, consistent label values
        //    var samples = new List<ChatData>
        //{
        //    new ChatData { SentimentText = "Amazing product", Sentiment = true },
        //    new ChatData { SentimentText = "Worst experience", Sentiment = false },
        //    new ChatData { SentimentText = "Just okay", Sentiment = true }
        //};

        //    var data = mlContext.Data.LoadFromEnumerable(samples);

            //Train Model
            var model = pipeLine.Fit(dataView);

            //save Model
            mlContext.Model.Save(model, dataView.Schema, modelpath);
            Console.WriteLine("Model trained and saved succesfuly");


        }
    }

}

using DataGuard.MachineLearningModels;
using DataGuard.Models.Results;
using System.IO.Pipelines;

namespace DataGuard.OutputServices.formatters
{
    public class EnglishLoggingFormatter : ILoggingFormatter
    {
        public string FormatLoading(LoadResult loadResult)
        {
            string format = "\n=== Loading ===\n";
            if (!loadResult.ExecutedSuccessfully)
            {
                format += $"Loading Failed!\n";
                format += $"Error: {string.Join(",", loadResult.Errors)} \n";
            }
            else
                format += "Loading From File Success!";
            return format;
        }
        public string FormatSaving(SaveResult saveResult)
        {
            string format = "\n=== Saving ===\n";
            if (!saveResult.ExecutedSuccessfully)
            {
                format += $"Saving Failed!\n";
                format += $"Error: {string.Join(",", saveResult.Errors)} \n";
            }
            else
                format += "Saving To File Success!";
            return format;
        }
        public string FormatParsing(ParserResult parserResult)
        {
            string format = "\n=== Parsing ===\n";
            if (!parserResult.ExecutedSuccessfully)
            {
                format += $"Parsing Failed!\n";
                format += $"Error: {string.Join(",", parserResult.Errors)} \n";
            }
            else
                format += "Parsing Data Success!";
            return format;
        }
        public string FormatTraining(TrainingResult trainingResult)
        {
            string format = "\n=== Training ===\n";
            if (!trainingResult.IsSuccess)
            {
                format += $"Training Failed!\n";
                format += $"Error: {trainingResult.Error} \n";
            }
            else
                format += $"Training Model Success! training on: {trainingResult.Lines}";
            return format;
        }
        public string FormatPrediction(Prediction prediction)
        {
            string format = "\n=== Prediction ===\n";
            if (!prediction.HasPrediction)
            {
                format += $"Prediction Failed!\n";
                format += $"Error: {prediction.Error} \n";
            }
            else
            {
                format += $"Prediction Result: {prediction.PredictionResult} \n";
                float sum = prediction.EvaluationResult.Values.Sum();
                foreach (var (k,v) in prediction.EvaluationResult)
                {
                     
                    format += $"{k}: {v/sum*100:F2}%\n";
                }
            }
            return format;
        }

    }
}
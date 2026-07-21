using DataGuard.MachineLearningModels;
using DataGuard.Models.Results;

namespace DataGuard.OutputServices.formatters
{
    public class EnglishLoggingFormatter : ILoggingFormatter
    {
        public string FormatLoading(LoadResult loadResult)
        {
            string format = "";
            return format;
        }
        public string FormatSaving(SaveResult saveResult)
        {
            string format = "";
            return format;
        }
        public string FormatParsing(ParserResult parserResult)
        {
            string format = "";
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
                format += "Training Model Success!";
            return format;
        }
        public string FormatPrediction(Prediction prediction)
        {
            string format = "";
            return format;
        }

    }
}
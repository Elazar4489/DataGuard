using System.Diagnostics.Contracts;
using DataGuard.MachineLearningModels;
using DataGuard.Models.Results;

namespace DataGuard.OutputServices.formatters
{
    public interface ILoggingFormatter
    {
        public string FormatLoading(LoadResult loadResult);
        public string FormatSaving(SaveResult saveResult);
        public string FormatParsing(ParserResult parserResult);
        public string FormatTraining(TrainingResult trainingResult);
        public string FormatPrediction(Prediction prediction);

    }
}
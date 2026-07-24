using System.Dynamic;
using DataGuard.MachineLearningModels;
using DataGuard.Models.Classes;
using DataGuard.Models.Interfaces;
using DataGuard.Models.Results;
using DataGuard.orchestrator.Pipeline;
using DataGuard.OutputServices.formatters;
using DataGuard.OutputServices.interactiveServices;
using DataGuard.OutputServices.Loggers;

namespace DataGuard.orchestrator.AppControllers
{
    public class BatchProgramRunner : IAppController
    {
        private ILogger _logger;
        private ILoggingFormatter _loggingFormatter;

        public BatchProgramRunner(ILogger logger, ILoggingFormatter loggingFormatter)
        {
            _logger = logger;
            _loggingFormatter = loggingFormatter;
        }
        public void Run(MLPipeLine MLPipeLine, ILoader loader, IParser parser, ISaver saver, ILoader? loaderInput)
        {
            if (loaderInput is null)
            {
                throw new ArgumentNullException();
            }
            // step 1 : loading from the loader
            LoadResult loadResult = loader.Load();
            _logger.Log(_loggingFormatter.FormatLoading(loadResult));

            // step 2 : Parsing into objects
            ParserResult parserResult = parser.Parse(loadResult.Data);
            _logger.Log(_loggingFormatter.FormatParsing(parserResult));

            //step 3 : Training Model
            TrainingResult trainingResult = MLPipeLine.TrainModel(parserResult.Record);
            _logger.Log(_loggingFormatter.FormatTraining(trainingResult));

            // step 3 : loading input from the loaderInput
            LoadResult loadInputResult = loaderInput.Load();
            _logger.Log(_loggingFormatter.FormatLoading(loadInputResult));

            // step 4 : Parsing into objects
            ParserResult parserInputResult = parser.Parse(loadInputResult.Data);
            _logger.Log(_loggingFormatter.FormatParsing(parserInputResult));

            // step 5 : predict the input and update them in parserInputResult
            foreach (Record record in parserInputResult.Record.Records)
            {
                Prediction prediction = MLPipeLine.Predict(record);
                _logger.Log(_loggingFormatter.FormatPrediction(prediction));
                record.Label = prediction.PredictionResult;
                //string lableKey = record.Featuers.Keys.Last();
                //record.Featuers[lableKey] = prediction.PredictionResult;
            }

            // step 6 : DeParsing from objects to  list of strings
            List<string> DeParsingRecords = parser.DeParser(parserInputResult.Record);

            // step 7 : Saving to new CSV file
            saver.Save(DeParsingRecords);
        }
    }
}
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
    public class InteractiveProgramRunner : IAppController
    {
        private ILogger _logger;
        private ILoggingFormatter _loggingFormatter;
        private IMenuFormatter _menuFormatter;
        private IInteractive _interactive;

        public InteractiveProgramRunner(ILogger logger, ILoggingFormatter loggingFormatter, IMenuFormatter menuFormatter, IInteractive interactive)
        {
            _logger = logger;
            _loggingFormatter = loggingFormatter;
            _menuFormatter = menuFormatter;
            _interactive = interactive;
        }
        public void Run(MLPipeLine MLPipeLine, ILoader loader, IParser parser, ISaver saver, ILoader? loaderInput = null)
        {
            // step 1 : loading from the loader
            LoadResult loadResult = loader.Load();
            _logger.Log(_loggingFormatter.FormatLoading(loadResult));

            // step 2 : Parsing into objects
            ParserResult parserResult = parser.Parse(loadResult.Data);
            _logger.Log(_loggingFormatter.FormatParsing(parserResult));

            //step 3 : Training Model
            TrainingResult trainingResult = MLPipeLine.TrainModel(parserResult.Record);
            _logger.Log(_loggingFormatter.FormatTraining(trainingResult));
            if (! trainingResult.IsSuccess) return; 

            //step 4: loop and predict
            List<string> features = parserResult.Record.Records[0].Featuers.Keys.ToList();
            bool isRunning = true;
            while (isRunning)
            {
                Record? record = GetRecord(features);
                if (record is null)
                    isRunning = false;
                
                else
                {
                    Prediction prediction= MLPipeLine.Predict(record);
                    _logger.Log(_loggingFormatter.FormatPrediction(prediction));
                }
                
            }

            
            



            
        }

        private Record? GetRecord(List<string> features)
        {
            Dictionary<string, string> data = new();
            foreach(string feature in features)
            {
                string? value =_interactive.GetInput(_menuFormatter.FormatAskForFeature(feature));
                if (string.IsNullOrWhiteSpace(value))
                    return null;
                data[feature] = value;
            }
            return new Record(data, null);
        }

        
    }
}
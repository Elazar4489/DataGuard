//using System.Dynamic;
//using DataGuard.MachineLearningModels;
//using DataGuard.Models.Classes;
//using DataGuard.Models.Interfaces;
//using DataGuard.Models.Results;
//using DataGuard.orchestrator.Pipeline;
//using DataGuard.OutputServices.formatters;
//using DataGuard.OutputServices.interactiveServices;
//using DataGuard.OutputServices.Loggers;

//namespace DataGuard.orchestrator.AppControllers
//{
//    public class BatchProgramRunner 
//    {
//        private ILogger _logger;
//        private ILoggingFormatter _loggingFormatter;

//        public BatchProgramRunner(ILogger logger, ILoggingFormatter loggingFormatter)
//        {
//            _logger = logger;
//            _loggingFormatter = loggingFormatter;
//        }
//        public void Run(MLPipeLine MLPipeLine, ILoader loader, IParser parser, ISaver saver)
//        {
//            // step 1 : loading from the loader
//            LoadResult loadResult = loader.Load();
//            _logger.Log(_loggingFormatter.FormatLoading(loadResult));

//            // step 2 : Parsing into objects
//            ParserResult parserResult = parser.Parse(loadResult.Data);
//            _logger.Log(_loggingFormatter.FormatParsing(parserResult));

//            //step 3 : Training Model
//            TrainingResult trainingResult = MLPipeLine.TrainModel(parserResult.Record);
//            _logger.Log(_loggingFormatter.FormatTraining(trainingResult));

//            //step 4: loop and predict
//            List<string> features = parserResult.Record.Records[0].Featuers.Keys.ToList();
//            bool isRunning = true;
//            while (isRunning)
//            {
//                Record? record = GetRecord(features);
//                if (record is null)
//                    isRunning = false;

//                else
//                {
//                    Prediction prediction = MLPipeLine.Predict(record);
//                    _logger.Log(_loggingFormatter.FormatPrediction(prediction));
//                }

//            }
//        }
//    }
//}
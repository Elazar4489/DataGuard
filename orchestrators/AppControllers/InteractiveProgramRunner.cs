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
        public void Run(MLPipeLine MLPipeLine, ILoader loader, IParser parser, ISaver saver)
        {
            // step 1 : loading from the loader
            LoadResult loadResult = loader.Load();
            _logger.Log(_loggingFormatter.FormatLoading(loadResult));

            // step 2 : Parsing into objects
            ParserResult parserResult = parser.Parse(loadResult.Data);
            _logger.Log(_loggingFormatter.FormatParsing(parserResult));

            //step 3 : Training Model
            TrainingResult trainingResult = MLPipeLine.TrainModel(parserResult.Record);
            
        }
    }
}
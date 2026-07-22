using System.Linq.Expressions;
using DataGuard.MachineLearningModels;
using DataGuard.MachineLearningModels.NaiveBayes;
using DataGuard.Models.Classes;
using DataGuard.Models.Interfaces;
using DataGuard.orchestrator.AppControllers;
using DataGuard.orchestrator.Pipeline;
using DataGuard.OutputServices.formatters;
using DataGuard.OutputServices.interactiveServices;
using DataGuard.OutputServices.Loggers;

namespace DataGuard
{
    public class Program
    {
        public static List<int> lengthOptions = new([1]); // in every option we should add here
        public static void Main(string[] parameters)
        {
            if (!IsValidLength(parameters.Length))
            {
                Console.WriteLine($"invalid parameters: {string.Join(",",parameters)}");
                return;
            }
            string inputPath = parameters[0];
            string outputPath = "";
            if (parameters.Length > 1)
            {
                outputPath = parameters[1];
            }

            IModelTrainer modelTrainer = new NaiveBayesTrainer();
            IModelPredicter modelPredicter = new NaiveBayesPredicter();
            MLPipeLine mlPipeLine = new(modelTrainer, modelPredicter);
            ILoader loader = new CSVLoader(inputPath);
            ISaver saver = new Saver(outputPath);
            IParser parser = new Parser();

            IAppController appController = ChooseStrategyAppController(parameters);
            appController.Run(mlPipeLine, loader, parser, saver);

        }

        public static bool IsValidLength(int length)
        {
            
            foreach(int lengthOption in lengthOptions)
                if (lengthOption == length)
                    return true;
            return false;
        }

        public static IAppController ChooseStrategyAppController(string[] parameters)
        {
            ILogger logger = new ConsoleLogger();
            ILoggingFormatter loggingFormatter = new EnglishLoggingFormatter();
            IInteractive interactive = new ConsoleInteractive();
            IMenuFormatter menuFormatter = new EnglishMenuFormatter();


            //should add here if for every option

            // if contain "1":

            IAppController appController = new InteractiveProgramRunner(logger, loggingFormatter,menuFormatter, interactive );
            return appController;


    
            

        }
    }
}
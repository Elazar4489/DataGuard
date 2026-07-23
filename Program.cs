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
        public static List<int> lengthOptions = new([1, 2]); // in every option we should add here
        public static void Main(string[] parameters)
        {
            if (!IsValidLength(parameters.Length))
            {
                Console.WriteLine($"invalid parameters: {string.Join(",",parameters)}");
                return;
            }
            string trainingPath = parameters[0];
            string inputPath = "";
            string outputPath = "predictions.csv";
            if (parameters.Length > 1)
            {
                inputPath = parameters[1];
            }

            IModelTrainer modelTrainer = new NaiveBayesTrainer();
            IModelPredicter modelPredicter = new NaiveBayesPredicter();
            MLPipeLine mlPipeLine = new(modelTrainer, modelPredicter);
            ILoader loader = new CSVLoader(trainingPath);
            ILoader loaderInput = new CSVLoader(inputPath);
            ISaver saver = new Saver(outputPath);
            IParser parser = new Parser();

            IAppController appController = ChooseStrategyAppController(parameters);
            appController.Run(mlPipeLine, loader, parser, saver, loaderInput);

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

            if (parameters.Length > 1)
            {
                IAppController appControllerBatch = new BatchProgramRunner(logger, loggingFormatter);
                return appControllerBatch;

            }

            IAppController appController = new InteractiveProgramRunner(logger, loggingFormatter,menuFormatter, interactive );
            return appController;


    
            

        } 
    }
}
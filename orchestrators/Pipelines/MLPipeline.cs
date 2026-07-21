using DataGuard.Exceptions;
using DataGuard.MachineLearningModels;
using DataGuard.Models.Classes;
using DataGuard.Models.Results;

namespace DataGuard.orchestrator.Pipeline
{
    public class MLPipeLine
    {
        private IMLModel? _mlModel;
        private IModelTrainer _modelTrainer;
        private IModelPredicter _modelPredicter;

        public MLPipeLine(IModelTrainer modelTrainer , IModelPredicter modelPredicter)
        {
            _modelTrainer = modelTrainer;
            _modelPredicter = modelPredicter;
        }
        public TrainingResult TrainModel(Dataset dataset)
        {
            try
            {
                _mlModel = _modelTrainer.Train(dataset);
                return TrainingResult.Success(dataset.Records.Count);
            }
            catch (TrainingException e)
            {
                return TrainingResult.Fail(e.Message);
            }
        }

        public Prediction Predict(Record record)
        {
            if (_mlModel is null)
            {
                return Prediction.Fail("NO MODEL TRAINED YET");
            }

            return _modelPredicter.Predict(_mlModel, record);
        }
        
        
    }
}
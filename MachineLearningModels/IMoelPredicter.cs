using DataGuard.Models.Classes;

namespace DataGuard.MachineLearningModels
{
    public interface IModelPredicter
    {
        public Prediction Predict(IMLModel mlModel, Record record);
    }
}
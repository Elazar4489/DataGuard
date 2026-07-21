using DataGuard.MachineLearningModels;
using DataGuard.Models.Classes;

namespace DataGuard.Pipeline
{
    public interface IMLPipeLine
    {
        public IMLModel CreateModel(Dataset dataset);
        // should add Predict 
    }
}
using System.Data;
using DataGuard.Models;

namespace DataGuard.MachineLearningModels
{
    public interface IModelTrainer
    {
        public IMLModel Train(Dataset dataset);
    }
}
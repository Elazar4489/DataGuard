using System.Data;
using DataGuard.Models;
using DataGuard.Models.Classes;

namespace DataGuard.MachineLearningModels
{
    public interface IModelTrainer
    {
        public IMLModel Train(Dataset dataset);
    }
}
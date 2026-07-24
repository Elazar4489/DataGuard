using DataGuard.Models.Classes;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataGuard.MachineLearningModels.NaiveBayes
{
    public class NaiveBayesPredicter : IModelPredicter
    {
        public Prediction Predict(IMLModel mlModel, Record record)
        {
            NaiveBayesModel model = (NaiveBayesModel)mlModel;
            string bestLabel = "";
            float bestScore = 0;
            Dictionary<string, float> evaluationResult = new Dictionary<string, float>();
            Dictionary<string, float> Predicts = new Dictionary<string, float>();
            foreach (string lable in model.Labels)
            {
                float score = model.Priors[lable];
                foreach (var (feature, value) in record.Featuers)
                {
                    if (model.Cond.TryGetValue((lable, feature, value), out float val))
                    {
                        Console.WriteLine($"{lable},{feature}, {value}");
                        score *= val;
                    }
                    else
                    {
                        score *= model.Unseen[(lable, feature)];
                        Console.WriteLine($"{lable} : {feature}");
                    }
                }
                evaluationResult.Add(lable, score);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestLabel = lable;
                }
            }
            if (string.IsNullOrEmpty(bestLabel))
            {
                return Prediction.Fail("Prediction didn't create.");
            }
            return Prediction.Success(bestLabel, evaluationResult);
        }
    }
}
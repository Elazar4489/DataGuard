namespace DataGuard.MachineLearningModels
{
    public class Prediction
    {
        public string PredictionResult {get; set;}
        public Dictionary<string, float> EvaluationResult {get; set;}

        public Prediction(string predictionResult, Dictionary<string, float> evaluationResult)
        {
            PredictionResult = predictionResult;
            EvaluationResult = evaluationResult;
        }
    }


}
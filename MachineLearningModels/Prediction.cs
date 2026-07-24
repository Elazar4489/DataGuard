namespace DataGuard.MachineLearningModels
{
    public class Prediction
    {
        public bool HasPrediction{get;}
        public string PredictionResult {get;}
        public Dictionary<string, float> EvaluationResult {get;}
        public string Error{ get;}

        public Prediction(string predictionResult, Dictionary<string, float> evaluationResult, bool hasPrediction, string error )
        {
            PredictionResult = predictionResult;
            EvaluationResult = evaluationResult;
            HasPrediction = hasPrediction;
            Error = error;
            
        }

        public static Prediction Fail(string error)
        {
            return new Prediction("", new(), false, error );
        }

        public static Prediction Success(string predictionResult, Dictionary<string, float> evaluationResult)
        {
            return new Prediction(predictionResult, evaluationResult, true, "");
        }
    }


}
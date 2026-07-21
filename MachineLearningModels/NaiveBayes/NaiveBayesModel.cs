namespace DataGuard.MachineLearningModels.NaiveBayes
{
    public class NaiveBayesModel : IMLModel
    {
        public List<string> Labels {get;}
        public Dictionary<string, float> Priors {get;}
        public Dictionary <(string, string, string), float> Cond {get;}
        public Dictionary  <(string, string), float> Unseen{get;}

        public NaiveBayesModel(List<string> labels,  Dictionary<string, float> priors, 
                                Dictionary <(string, string, string), float> cond , Dictionary  <(string, string), float> unseen )
        {
            Labels = labels;
            Priors = priors;
            Cond = cond;
            Unseen = unseen;
        }

    }
}
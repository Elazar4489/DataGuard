using System.Data;
using DataGuard.Exceptions;
using DataGuard.Models.Classes;

namespace DataGuard.MachineLearningModels.NaiveBayes
{
    public class NaiveBayesTrainer: IModelTrainer
    {
        public IMLModel Train(Dataset dataset)
        {
            List<string> labels =  GetLables(dataset);
            Dictionary<string, float>  priors =  GetPiors(dataset, labels);
            Dictionary  <(string, string), float> unseen = GetUnseen(dataset, labels);
            Dictionary <(string, string, string), float> cond =  GetCond(dataset,  labels);
            IMLModel naiveBayesModel = new NaiveBayesModel(
                labels: labels,
                priors: priors,
                unseen: unseen,
                cond: cond

            );
            return naiveBayesModel;
        }

        private List<string> GetLables(Dataset dataset)
        {
            if (dataset.Records.Count == 0)
            {
                throw new TrainingException($"Empty training set");
            }
            List<string?> labels = dataset.Records.Select(r=> r.Label).ToList();
            
            if (labels.Where(l => l == null).Count() > 0)
            {
                throw new TrainingException($"Got Training data but there are some with NO labels");
            }
            return labels.OfType<string>().Distinct().ToList();
        }

        private Dictionary<string , float> GetPiors(Dataset dataset, List<string> lables)
        {
            Dictionary<string ,float> piors =  new Dictionary<string, float>();
            foreach(string lable in lables)
            {
                piors[lable] = dataset.Records.Count(r=> r.Label == lable)/ (float)dataset.Records.Count;
            }
            return piors;
        }

        private Dictionary  <(string, string), float> GetUnseen(Dataset dataset, List<string> lables)
        {
            Dictionary  <(string, string), float>  unseens = new ();
            List<string> features = new(dataset.Records[0].Featuers.Keys.ToList());
            int V = 1;
            foreach (string lable in lables)
            { 
                foreach (string feature in features)
                {
                    int possibleValues = dataset.Records.Select(r=> r.Featuers[feature]).Distinct().Count();
                    unseens[(lable, feature)] = (float)V/(dataset.Records.Where(r=> r.Label == lable).Count() + possibleValues * V);
                }
            }
            return unseens;
        }

        private Dictionary <(string, string, string), float> GetCond(Dataset dataset , List<string> lables)
        {
            Dictionary <(string, string, string), float> cond = new();
            List<string> features = (List<string>)dataset.Records[0].Featuers.Keys.ToList();
            int featuresCount = features.Count;
            int V = 1;
            foreach (string lable in lables)
            {
                int lableCount = dataset.Records.Where(r=> r.Label == lable).Count();
                foreach(string feature in features)
                {
                    List<string> values = dataset.Records.Select(r=> r.Featuers[feature]).Distinct().ToList();
                    int distinctValuesCount = values.Count;
                    foreach (string value in values)
                    {
                        int valueWhenLable = dataset.Records.Where(r=>  r.Label ==  lable && r.Featuers[feature] == value).Count();
                        float probalblity = (V + (float)valueWhenLable) / (lableCount + distinctValuesCount*V);
                        cond [(lable, feature, value)] = probalblity;
                    }
                }

            }

            return cond;
        }

        public void Test(Dataset dataset)
        {
            System.Console.WriteLine("Testing the Get Labeles");
            System.Console.WriteLine(string.Join(",",GetLables(dataset)));
            System.Console.WriteLine("------------------------");
            System.Console.WriteLine("Testing Get Piors");
            System.Console.WriteLine(string.Join(",", GetPiors(dataset, GetLables(dataset))));
            System.Console.WriteLine("------------------------");
            System.Console.WriteLine("testing unseen:");
            System.Console.WriteLine(string.Join(",", GetUnseen(dataset, GetLables(dataset))));
            System.Console.WriteLine("------------------------");
            System.Console.WriteLine("testing cond:");
            System.Console.WriteLine(string.Join(",", GetCond(dataset,  GetLables(dataset))));
        

        }
        
    }
}
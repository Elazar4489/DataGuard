using System.Net.Mail;

namespace DataGuard.Models.Results
{
    public class TrainingResult
    {
        public bool IsSuccess {get;}
        public string Error {get;}
        
        public TrainingResult(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static TrainingResult Success()
        {
            return new TrainingResult(true, "");
        }

        public static TrainingResult Fail(string error)
        {
            return new TrainingResult(false, error);
        }
    }
}
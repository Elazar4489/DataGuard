using System.Net.Mail;

namespace DataGuard.Models.Results
{
    public class TrainingResult
    {
        public bool IsSuccess {get;}
        public string Error {get;}
        public int Lines {get;}
        
        public TrainingResult(bool isSuccess, string error, int lines)
        {
            IsSuccess = isSuccess;
            Error = error;
            Lines = lines;
        }

        public static TrainingResult Success(int lines)
        {
            return new TrainingResult(true, "", lines);
        }

        public static TrainingResult Fail(string error)
        {
            return new TrainingResult(false, error, 0);
        }
    }
}
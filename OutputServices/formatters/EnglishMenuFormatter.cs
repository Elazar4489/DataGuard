namespace DataGuard.OutputServices.formatters
{
    public class EnglishMenuFormatter: IMenuFormatter
    {
        public string FormatAskForFeature(string featureName)
        {
            return $"Please enter value for {featureName}";
        }
        
    }
}
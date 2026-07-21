using System.Diagnostics.Contracts;

namespace DataGuard.OutputServices.formatters
{
    public interface IMenuFormatter
    {
        public string FormatAskForFeature(string featureName);
        
    }
}
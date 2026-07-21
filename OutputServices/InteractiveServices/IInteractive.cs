using System.Diagnostics.Contracts;

namespace DataGuard.OutputServices.interactiveServices
{
    public interface IInteractive
    {
        public string? GetInput(string message);
        public void Display(string message);
    }
}
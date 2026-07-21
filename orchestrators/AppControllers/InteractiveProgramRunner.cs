using DataGuard.Models.Interfaces;
using DataGuard.orchestrator.Pipeline;

namespace DataGuard.orchestrator.AppControllers
{
    public class InteractiveProgramRunner : IAppController
    {
        public void Run(MLPipeLine mLPipeLine, ILoader loader, ISaver saver)
        {
            
        }
    }
}
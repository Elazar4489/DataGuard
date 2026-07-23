using DataGuard.Models.Interfaces;
using DataGuard.orchestrator.Pipeline;

namespace DataGuard.orchestrator.AppControllers
{
    public interface IAppController
    {
        public void Run(MLPipeLine mLPipeLine, ILoader loader, IParser parser, ISaver saver, ILoader? loaderInput = null);
    }
}
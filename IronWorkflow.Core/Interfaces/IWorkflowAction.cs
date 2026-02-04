using System.Collections.Generic;
using System.Threading.Tasks;

namespace IronWorkflow.Core.Interfaces
{
    public interface IWorkflowAction
    {
        string ActionType { get; }
        Task ExecuteAsync(Dictionary<string, string> parameters);
    }
}

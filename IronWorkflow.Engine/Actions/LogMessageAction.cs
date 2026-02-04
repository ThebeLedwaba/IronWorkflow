using IronWorkflow.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IronWorkflow.Engine.Actions
{
    public class LogMessageAction : IWorkflowAction
    {
        private readonly ILogger<LogMessageAction> _logger;
        public string ActionType => "LogMessage";

        public LogMessageAction(ILogger<LogMessageAction> logger)
        {
            _logger = logger;
        }

        public Task ExecuteAsync(Dictionary<string, string> parameters)
        {
            var message = parameters.GetValueOrDefault("Message", "No message provided");
            _logger.LogInformation("[Automation] Workflow Log: {Message}", message);
            return Task.CompletedTask;
        }
    }
}

using IronWorkflow.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace IronWorkflow.Engine.Actions
{
    public class CopyFileAction : IWorkflowAction
    {
        private readonly ILogger<CopyFileAction> _logger;
        public string ActionType => "CopyFile";

        public CopyFileAction(ILogger<CopyFileAction> logger)
        {
            _logger = logger;
        }

        public Task ExecuteAsync(Dictionary<string, string> parameters)
        {
            var source = parameters.GetValueOrDefault("Source", string.Empty);
            var destination = parameters.GetValueOrDefault("Destination", string.Empty);

            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(destination))
            {
                _logger.LogWarning("CopyFileAction failed: Source or Destination missing.");
                return Task.CompletedTask;
            }

            if (File.Exists(source))
            {
                File.Copy(source, destination, true);
                _logger.LogInformation("[Automation] Copied file from {Source} to {Destination}", source, destination);
            }
            else
            {
                _logger.LogWarning("[Automation] Source file not found: {Source}", source);
            }

            return Task.CompletedTask;
        }
    }
}

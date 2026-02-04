using IronWorkflow.Core.Interfaces;
using IronWorkflow.Core.Models;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IronWorkflow.Engine.Jobs
{
    [DisallowConcurrentExecution]
    public class WorkflowJob : IJob
    {
        private readonly ILogger<WorkflowJob> _logger;
        private readonly IEnumerable<IWorkflowAction> _actions;

        public WorkflowJob(ILogger<WorkflowJob> logger, IEnumerable<IWorkflowAction> actions)
        {
            _logger = logger;
            _actions = actions;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var workflow = context.JobDetail.JobDataMap.Get("Workflow") as Workflow;
            if (workflow == null) return;

            _logger.LogInformation("Starting execution of workflow: {WorkflowName} ({WorkflowId})", workflow.Name, workflow.Id);

            foreach (var step in workflow.Steps.OrderBy(s => s.Sequence))
            {
                var action = _actions.FirstOrDefault(a => a.ActionType == step.ActionType);
                if (action != null)
                {
                    try
                    {
                        await action.ExecuteAsync(step.Parameters);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error executing step {StepId} of type {ActionType}", step.Id, step.ActionType);
                        break; // Stop workflow on error
                    }
                }
                else
                {
                    _logger.LogWarning("No action implementation found for type: {ActionType}", step.ActionType);
                }
            }

            _logger.LogInformation("Finished execution of workflow: {WorkflowName}", workflow.Name);
        }
    }
}

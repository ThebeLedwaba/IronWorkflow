using System;
using System.Collections.Generic;

namespace IronWorkflow.Core.Models
{
    public class Workflow
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public List<WorkflowStep> Steps { get; set; } = new();
        public string Trigger { get; set; } = "Schedule"; // e.g., Schedule, FileWatcher
        public string CronExpression { get; set; } = string.Empty;
    }

    public class WorkflowStep
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ActionType { get; set; } = string.Empty; // e.g., CopyFile, LogMessage, HttpRequest
        public Dictionary<string, string> Parameters { get; set; } = new();
        public int Sequence { get; set; }
    }

    public enum ExecutionStatus
    {
        Pending,
        Running,
        Success,
        Failed
    }

    public class ExecutionResult
    {
        public string ExecutionId { get; set; } = Guid.NewGuid().ToString();
        public string WorkflowId { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public ExecutionStatus Status { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}

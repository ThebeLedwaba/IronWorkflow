using IronWorkflow.Core.Interfaces;
using IronWorkflow.Engine.Actions;
using IronWorkflow.Engine.Jobs;
using IronWorkflow.Core.Models;
using Quartz;
using Serilog;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/workflow_log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSerilog();

// Register Actions
builder.Services.AddSingleton<IWorkflowAction, LogMessageAction>();
builder.Services.AddSingleton<IWorkflowAction, CopyFileAction>();

// Configure Quartz
builder.Services.AddQuartz(q =>
{
    // Sample Workflow Definition
    var sampleWorkflow = new Workflow
    {
        Name = "Periodic Backup Workflow",
        CronExpression = "0/30 * * * * ?", // Every 30 seconds
        Steps = new List<WorkflowStep>
        {
            new WorkflowStep { 
                ActionType = "LogMessage", 
                Sequence = 1, 
                Parameters = new Dictionary<string, string> { { "Message", "Starting backup task..." } } 
            },
            new WorkflowStep { 
                ActionType = "CopyFile", 
                Sequence = 2, 
                Parameters = new Dictionary<string, string> { 
                    { "Source", "README.md" }, 
                    { "Destination", "backup_README.md" } 
                } 
            },
            new WorkflowStep { 
                ActionType = "LogMessage", 
                Sequence = 3, 
                Parameters = new Dictionary<string, string> { { "Message", "Backup completed successfully." } } 
            }
        }
    };

    var jobKey = new JobKey("PeriodicBackup");
    q.AddJob<WorkflowJob>(opts => opts.WithIdentity(jobKey).UsingJobData(new JobDataMap { { "Workflow", sampleWorkflow } }));
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("PeriodicBackupTrigger")
        .WithCronSchedule(sampleWorkflow.CronExpression));
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var host = builder.Build();
host.Run();

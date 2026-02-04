# IronWorkflow: Distributed Task Automation Engine

IronWorkflow is a high-performance background service designed for enterprise-grade automation. It allows users to define multi-step workflows in a structured format and executes them reliably with built-in scheduling and error handling.

## 🚀 Key Features

- **Quartz.NET Integration**: Advanced CRON-based scheduling for precise task execution.
- **Workflow Action Pattern**: Extensible architecture allowing for new automation modules (Log, File, HTTP, etc.).
- **Dependency Injection**: Fully decoupled components using the modern .NET Generic Host.
- **Structured Logging**: Integrated with **Serilog** for detailed audit trails and file-based logging.
- **Parallel Execution**: Capable of running multiple independent workflows simultaneously with managed thread pools.

## 🏗️ Architecture

```mermaid
graph TD
    Trigger[Cron Schedule / Quartz] --> Engine[Workflow Job]
    Engine --> Dispatcher[Action Dispatcher]
    Dispatcher --> Action1[Step 1: Log]
    Dispatcher --> Action2[Step 2: Copy File]
    Dispatcher --> Action3[Step 3: API Request]
    Action1 & Action2 & Action3 --> DB[(Audit Logs)]
```

## 🛠️ Automated Actions

- **LogMessage**: Log structured information to the console and files.
- **CopyFile**: Automate file management and backup processes.
- **HttpRequest** (Extendable): Seamlessly integrate with external REST APIs.

## 🏁 Getting Started

1. **Build the solution**:
   ```bash
   dotnet build
   ```

2. **Run the Engine**:
   ```bash
   cd IronWorkflow.Engine
   dotnet run
   ```

3. **Check Logs**:
   Observe the console output or check the generated `logs/workflow_log.txt` file to see the automation in action!

---
Showcasing robust, scalable automation patterns in C#.

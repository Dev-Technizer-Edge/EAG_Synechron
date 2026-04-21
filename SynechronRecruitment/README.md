# Synechron Recruitment Agent — MVP

Semantic Kernel + Azure OpenAI on .NET 9.

## Prerequisites

1. Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
2. An Azure OpenAI resource with a `gpt-4o` deployment

## Setup

### 1. Set your Azure OpenAI key as an environment variable

**Windows (Command Prompt — current session):**
```cmd
set AZURE_OPENAI_KEY=your_key_here
```

**Windows (permanent, via PowerShell):**
```powershell
[System.Environment]::SetEnvironmentVariable("AZURE_OPENAI_KEY", "your_key_here", "User")
```

### 2. Update appsettings.json

Edit `SynechronRecruitment.API/appsettings.json`:
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://YOUR-ACTUAL-RESOURCE.openai.azure.com/",
    "DeploymentName": "gpt-4o"
  }
}
```

### 3. Restore packages and run

```bash
cd SynechronRecruitment
dotnet restore
dotnet run --project SynechronRecruitment.API
```

Swagger UI will be available at: `https://localhost:5001/swagger`

## Test the endpoint

```bash
curl -X POST https://localhost:5001/api/recruitment/process-jd \
  -H "Content-Type: application/json" \
  -d '{
    "jdText": "We are looking for a Senior Java Developer in Pune with 5+ years experience in Spring Boot and Microservices. Max notice period 45 days. CTC range 15-22 LPA.",
    "jobRequisitionId": "JR-2024-001"
  }'
```

## Project structure

```
SynechronRecruitment.Core/        — Models + service interfaces + stub implementations
SynechronRecruitment.Agent/       — SK plugins, kernel builder, orchestrator
SynechronRecruitment.API/         — ASP.NET Core 9 Web API + DI wiring
```

## Key API change from document (SK 1.x)

The document used `ToolCallBehavior.AutoInvokeKernelFunctions` which is deprecated.
This MVP uses the current SK 1.x API: `FunctionChoiceBehavior.Auto()`.

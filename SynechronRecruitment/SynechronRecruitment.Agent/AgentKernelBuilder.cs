using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using SynechronRecruitment.Agent.Plugins;

namespace SynechronRecruitment.Agent;

public static class AgentKernelBuilder
{
    public static Kernel Build(IConfiguration config, IServiceProvider services)
    {
        var builder = Kernel.CreateBuilder();

        // Azure OpenAI — API key loaded from environment variable, never from config file
        builder.AddAzureOpenAIChatCompletion(
            deploymentName: config["AzureOpenAI:DeploymentName"]
                ?? throw new InvalidOperationException("AzureOpenAI:DeploymentName not set"),
            endpoint: config["AzureOpenAI:Endpoint"]
                ?? throw new InvalidOperationException("AzureOpenAI:Endpoint not set"),
            apiKey: Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY")
                ?? throw new InvalidOperationException("AZURE_OPENAI_KEY environment variable not set")
        );

        // Register plugins — wraps existing Core services
        builder.Plugins.AddFromObject(
            services.GetRequiredService<BenchQueryPlugin>(), "BenchQuery");
        builder.Plugins.AddFromObject(
            services.GetRequiredService<ResumeFormatterPlugin>(), "ResumeFormatter");
        builder.Plugins.AddFromObject(
            services.GetRequiredService<NotificationPlugin>(), "Notifications");

        return builder.Build();
    }
}

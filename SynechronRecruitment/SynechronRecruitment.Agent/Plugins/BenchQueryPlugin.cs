using System.ComponentModel;
using System.Text.Json;
using Microsoft.SemanticKernel;
using SynechronRecruitment.Agent.Services;
using SynechronRecruitment.Core.Services;

namespace SynechronRecruitment.Agent.Plugins;

public class BenchQueryPlugin(IBenchQueryService benchService, AnonymiserService anonymiser)
{
    [KernelFunction("query_bench_pool")]
    [Description("Query available bench employees matching the given skills, location, and notice period. " +
                 "Returns anonymised JSON profiles — no PII is included.")]
    public async Task<string> QueryBenchPool(
        [Description("Required skills as a comma-separated list, e.g. Java,Spring Boot,Kubernetes")]
        string skills,
        [Description("Target city, e.g. Pune, Mumbai, Bangalore. Pass empty string to search all locations.")]
        string location,
        [Description("Maximum acceptable notice period in days, e.g. 30 or 60")]
        int maxNoticePeriodDays)
    {
        var employees = await benchService.GetAvailableEmployees(skills, location, maxNoticePeriodDays);

        var profiles = employees
            .Select(e => anonymiser.Anonymise(e))
            .ToList();

        return JsonSerializer.Serialize(profiles, new JsonSerializerOptions { WriteIndented = false });
    }
}

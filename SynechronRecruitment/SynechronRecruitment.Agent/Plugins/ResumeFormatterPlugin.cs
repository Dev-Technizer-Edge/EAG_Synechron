using System.ComponentModel;
using Microsoft.SemanticKernel;
using SynechronRecruitment.Core.Services;

namespace SynechronRecruitment.Agent.Plugins;

public class ResumeFormatterPlugin(IResumeFormatterService formatter)
{
    [KernelFunction("format_resume")]
    [Description("Convert a raw employee resume to Synechron standard format. " +
                 "Returns the path to the formatted document.")]
    public async Task<string> FormatResume(
        [Description("Internal employee ID")]
        int employeeId,
        [Description("Target format: synechron_standard or synechron_technical")]
        string format = "synechron_standard")
    {
        var outputPath = await formatter.ConvertToSynechronFormat(employeeId, format);
        return $"Resume formatted successfully. Output: {outputPath}";
    }
}

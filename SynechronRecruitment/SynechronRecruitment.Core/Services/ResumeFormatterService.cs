using Microsoft.Extensions.Logging;

namespace SynechronRecruitment.Core.Services;

// Stub — replace with real Word/PDF generation in production
public class ResumeFormatterService(ILogger<ResumeFormatterService> logger) : IResumeFormatterService
{
    public Task<string> ConvertToSynechronFormat(int employeeId, string format)
    {
        var outputPath = $"resumes/employee_{employeeId}_{format}.docx";
        logger.LogInformation("Formatted resume for employee {Id} → {Path}", employeeId, outputPath);
        return Task.FromResult(outputPath);
    }
}

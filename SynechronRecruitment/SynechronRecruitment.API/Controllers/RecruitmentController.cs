using Microsoft.AspNetCore.Mvc;
using SynechronRecruitment.Agent.Services;

namespace SynechronRecruitment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecruitmentController(
    RecruitmentAgentService agentService,
    ILogger<RecruitmentController> logger) : ControllerBase
{
    /// <summary>
    /// Triggers the full agent pipeline: parse JD → match bench pool → shortlist → notify.
    /// </summary>
    [HttpPost("process-jd")]
    public async Task<IActionResult> ProcessJobRequirement([FromBody] ProcessJdRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.JdText))
            return BadRequest(new { error = "JdText is required." });

        logger.LogInformation("POST /api/recruitment/process-jd — JR: {JrId}", request.JobRequisitionId);

        try
        {
            var shortlist = await agentService.ProcessJobRequirement(
                request.JdText,
                request.JobRequisitionId ?? $"JR-{DateTime.UtcNow:yyyyMMddHHmmss}");

            return Ok(shortlist);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Agent pipeline failed for JR: {JrId}", request.JobRequisitionId);
            return StatusCode(500, new { error = "Agent pipeline failed. See server logs." });
        }
    }
}

public record ProcessJdRequest(
    string JdText,
    string? JobRequisitionId);

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using SynechronRecruitment.Core.Models;

namespace SynechronRecruitment.Agent.Services;

public class RecruitmentAgentService(Kernel kernel, ILogger<RecruitmentAgentService> logger)
{
    // SK 1.x: FunctionChoiceBehavior.Auto() replaces the deprecated ToolCallBehavior
    private readonly AzureOpenAIPromptExecutionSettings _autoSettings = new()
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
    };

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ShortlistResult> ProcessJobRequirement(
        string jdText,
        string jobRequisitionId)
    {
        logger.LogInformation("Agent pipeline started for JR: {JrId}", jobRequisitionId);

        // ── Step 1: Parse JD ─────────────────────────────────────────────────
        // Pure reasoning — no tools called here
        var parseResult = await kernel.InvokePromptAsync(
            """
            Extract the following fields from this job description and return as valid JSON only.
            No explanation, no markdown, no code fences — just the JSON object.

            Fields:
            - jobTitle (string)
            - requiredSkills (array of strings)
            - location (string, city name only)
            - minExperienceYears (integer)
            - maxNoticePeriodDays (integer)
            - ctcRangeMin (number, LPA)
            - ctcRangeMax (number, LPA)

            Job Description:
            {{$jd}}
            """,
            new KernelArguments { ["jd"] = jdText }
        );

        var parsedJd = JsonSerializer.Deserialize<ParsedJobDescription>(
            parseResult.ToString(), JsonOpts)
            ?? throw new InvalidOperationException("Failed to parse JD — LLM returned unexpected JSON.");

        logger.LogInformation("JD parsed. Role: {Title}, Skills: {Skills}, Location: {Loc}",
            parsedJd.JobTitle,
            string.Join(", ", parsedJd.RequiredSkills),
            parsedJd.Location);

        // ── Step 2: Match candidates ─────────────────────────────────────────
        // Agent autonomously calls query_bench_pool tool via FunctionChoiceBehavior.Auto
        var matchResult = await kernel.InvokePromptAsync(
            """
            You are a recruitment matching agent for Synechron.
            Find the best available candidates from the bench pool for this role.

            Role requirements:
            - Skills required: {{$skills}}
            - Location: {{$location}}
            - Minimum experience: {{$experience}} years
            - Maximum notice period: {{$notice}} days
            - CTC range: {{$ctcMin}} to {{$ctcMax}} LPA

            Instructions:
            1. Call the query_bench_pool tool with the skills, location, and notice period above.
            2. Score each returned candidate from 0 to 100 using:
               - Skill match: 60% weight
               - Location match: 20% weight
               - Notice period fit: 10% weight
               - CTC band fit: 10% weight
            3. Return the top 5 candidates as a JSON array, each with:
               internalId, score (0-100), matchedSkills (array), missingSkills (array),
               reasoning (one sentence), hasConflicts (boolean).

            Return only the JSON array. No explanation.
            """,
            new KernelArguments(_autoSettings)
            {
                ["skills"]     = string.Join(", ", parsedJd.RequiredSkills),
                ["location"]   = parsedJd.Location,
                ["experience"] = parsedJd.MinExperienceYears.ToString(),
                ["notice"]     = parsedJd.MaxNoticePeriodDays.ToString(),
                ["ctcMin"]     = parsedJd.CtcRangeMin.ToString(),
                ["ctcMax"]     = parsedJd.CtcRangeMax.ToString()
            }
        );

        // ── Step 3: Generate formatted shortlist ─────────────────────────────
        var shortlistResult = await kernel.InvokePromptAsync(
            """
            Generate a formatted shortlist report from these candidate match results.
            Return a JSON object matching this schema:
            {
              "jobRequisitionId": "{{$jrId}}",
              "summary": "one paragraph summary of the shortlist",
              "candidates": [
                {
                  "employeeId": <internalId from match>,
                  "name": "Candidate <rank>",
                  "score": <float 0-100>,
                  "reasoning": "<one sentence>",
                  "skills": [<matched skills>],
                  "missingSkills": [<missing skills>],
                  "isAvailable": true,
                  "hasConflicts": false
                }
              ]
            }

            Candidate match data:
            {{$candidates}}

            Return only valid JSON. No explanation.
            """,
            new KernelArguments
            {
                ["jrId"]       = jobRequisitionId,
                ["candidates"] = matchResult.ToString()
            }
        );

        // ── Step 4: Notify resource manager ─────────────────────────────────
        // Agent autonomously calls notify_resource_manager tool
        await kernel.InvokePromptAsync(
            """
            The shortlist for job requisition {{$jrId}} is ready.
            Notify the resource manager at recruitment-rm@synechron.com with a brief summary
            of the top candidates from this shortlist: {{$shortlist}}
            """,
            new KernelArguments(_autoSettings)
            {
                ["jrId"]      = jobRequisitionId,
                ["shortlist"] = shortlistResult.ToString()
            }
        );

        logger.LogInformation("Agent pipeline complete for JR: {JrId}", jobRequisitionId);

        var result = JsonSerializer.Deserialize<ShortlistResult>(
            shortlistResult.ToString(), JsonOpts)
            ?? new ShortlistResult { JobRequisitionId = jobRequisitionId };

        result.JobRequisitionId = jobRequisitionId;
        return result;
    }
}

using System.Text.Json.Serialization;

namespace SynechronRecruitment.Core.Models;

public class ParsedJobDescription
{
    [JsonPropertyName("jobTitle")]
    public string JobTitle { get; set; } = string.Empty;

    [JsonPropertyName("requiredSkills")]
    public string[] RequiredSkills { get; set; } = [];

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("minExperienceYears")]
    public int MinExperienceYears { get; set; }

    [JsonPropertyName("maxNoticePeriodDays")]
    public int MaxNoticePeriodDays { get; set; }

    [JsonPropertyName("ctcRangeMin")]
    public decimal CtcRangeMin { get; set; }

    [JsonPropertyName("ctcRangeMax")]
    public decimal CtcRangeMax { get; set; }
}

using System.Text.Json.Serialization;

namespace SynechronRecruitment.Core.Models;

public class ShortlistItem
{
    [JsonPropertyName("employeeId")]
    public int EmployeeId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("score")]
    public float Score { get; set; }

    [JsonPropertyName("reasoning")]
    public string Reasoning { get; set; } = string.Empty;

    [JsonPropertyName("skills")]
    public string[] Skills { get; set; } = [];

    [JsonPropertyName("missingSkills")]
    public string[] MissingSkills { get; set; } = [];

    [JsonPropertyName("isAvailable")]
    public bool IsAvailable { get; set; }

    [JsonPropertyName("hasConflicts")]
    public bool HasConflicts { get; set; }
}

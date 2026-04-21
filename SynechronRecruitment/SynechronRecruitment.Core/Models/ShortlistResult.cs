using System.Text.Json.Serialization;

namespace SynechronRecruitment.Core.Models;

public class ShortlistResult
{
    [JsonPropertyName("jobRequisitionId")]
    public string JobRequisitionId { get; set; } = string.Empty;

    [JsonPropertyName("candidates")]
    public List<ShortlistItem> Candidates { get; set; } = [];

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;
}

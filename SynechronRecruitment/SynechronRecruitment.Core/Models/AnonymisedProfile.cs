namespace SynechronRecruitment.Core.Models;

public class AnonymisedProfile
{
    public int InternalId { get; set; }
    public string[] Skills { get; set; } = [];
    public int ExperienceYrs { get; set; }
    public string LocationCity { get; set; } = string.Empty;
    public int NoticePeriod { get; set; }
    public string CtcBand { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public DateTime AvailableFrom { get; set; }
}

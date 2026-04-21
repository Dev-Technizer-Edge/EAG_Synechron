namespace SynechronRecruitment.Core.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string[] Skills { get; set; } = [];
    public string City { get; set; } = string.Empty;
    public int TotalExperienceYears { get; set; }
    public int NoticePeriodDays { get; set; }
    public decimal CurrentCtcLpa { get; set; }
    public bool IsOnBench { get; set; }
    public DateTime AvailableFromDate { get; set; }
}

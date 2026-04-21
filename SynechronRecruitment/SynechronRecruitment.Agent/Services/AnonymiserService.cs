using SynechronRecruitment.Core.Models;

namespace SynechronRecruitment.Agent.Services;

public class AnonymiserService
{
    public AnonymisedProfile Anonymise(Employee employee) => new()
    {
        InternalId    = employee.EmployeeId,
        Skills        = employee.Skills,
        ExperienceYrs = employee.TotalExperienceYears,
        LocationCity  = employee.City,
        NoticePeriod  = employee.NoticePeriodDays,
        CtcBand       = BandCtc(employee.CurrentCtcLpa),
        IsAvailable   = employee.IsOnBench,
        AvailableFrom = employee.AvailableFromDate
    };

    private static string BandCtc(decimal ctc) => ctc switch
    {
        < 8m  => "Under 8 LPA",
        < 12m => "8-12 LPA",
        < 18m => "12-18 LPA",
        < 25m => "18-25 LPA",
        < 35m => "25-35 LPA",
        _     => "35+ LPA"
    };
}

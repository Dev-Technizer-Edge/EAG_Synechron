namespace SynechronRecruitment.Core.Services;

public interface IResumeFormatterService
{
    Task<string> ConvertToSynechronFormat(int employeeId, string format);
}

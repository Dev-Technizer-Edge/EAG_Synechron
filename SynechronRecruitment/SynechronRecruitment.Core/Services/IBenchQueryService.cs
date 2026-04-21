using SynechronRecruitment.Core.Models;

namespace SynechronRecruitment.Core.Services;

public interface IBenchQueryService
{
    Task<List<Employee>> GetAvailableEmployees(
        string skills,
        string location,
        int maxNoticePeriod);
}

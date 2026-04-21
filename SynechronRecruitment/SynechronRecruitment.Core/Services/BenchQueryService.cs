using SynechronRecruitment.Core.Models;

namespace SynechronRecruitment.Core.Services;

// Stub implementation — replace with real EF Core / SQL queries in production
public class BenchQueryService : IBenchQueryService
{
    private static readonly List<Employee> StubPool =
    [
        new() { EmployeeId = 101, FullName = "Ravi Kumar",    Email = "ravi.k@synechron.com",   Skills = ["Java", "Spring Boot", "Microservices", "Kubernetes"], City = "Pune",      TotalExperienceYears = 6,  NoticePeriodDays = 30,  CurrentCtcLpa = 16m, IsOnBench = true,  AvailableFromDate = DateTime.Today },
        new() { EmployeeId = 102, FullName = "Priya Sharma",  Email = "priya.s@synechron.com",  Skills = ["Java", "Spring Boot", "REST APIs", "MySQL"],          City = "Pune",      TotalExperienceYears = 4,  NoticePeriodDays = 45,  CurrentCtcLpa = 12m, IsOnBench = true,  AvailableFromDate = DateTime.Today.AddDays(15) },
        new() { EmployeeId = 103, FullName = "Arjun Mehta",   Email = "arjun.m@synechron.com",  Skills = ["Python", "Django", "AWS", "Docker"],                  City = "Mumbai",    TotalExperienceYears = 5,  NoticePeriodDays = 30,  CurrentCtcLpa = 15m, IsOnBench = true,  AvailableFromDate = DateTime.Today },
        new() { EmployeeId = 104, FullName = "Sneha Patil",   Email = "sneha.p@synechron.com",  Skills = ["Java", "Angular", "Spring Boot", "PostgreSQL"],       City = "Pune",      TotalExperienceYears = 7,  NoticePeriodDays = 60,  CurrentCtcLpa = 20m, IsOnBench = true,  AvailableFromDate = DateTime.Today.AddDays(30) },
        new() { EmployeeId = 105, FullName = "Vikram Singh",  Email = "vikram.s@synechron.com", Skills = ["Java", "Spring Boot", "Kafka", "Microservices"],      City = "Bangalore", TotalExperienceYears = 8,  NoticePeriodDays = 30,  CurrentCtcLpa = 24m, IsOnBench = true,  AvailableFromDate = DateTime.Today },
        new() { EmployeeId = 106, FullName = "Ananya Joshi",  Email = "ananya.j@synechron.com", Skills = [".NET", "C#", "Azure", "SQL Server"],                  City = "Pune",      TotalExperienceYears = 5,  NoticePeriodDays = 30,  CurrentCtcLpa = 14m, IsOnBench = true,  AvailableFromDate = DateTime.Today },
        new() { EmployeeId = 107, FullName = "Rahul Nair",    Email = "rahul.n@synechron.com",  Skills = ["React", "Node.js", "TypeScript", "MongoDB"],          City = "Mumbai",    TotalExperienceYears = 4,  NoticePeriodDays = 45,  CurrentCtcLpa = 13m, IsOnBench = false, AvailableFromDate = DateTime.Today.AddDays(60) },
        new() { EmployeeId = 108, FullName = "Deepa Reddy",   Email = "deepa.r@synechron.com",  Skills = ["Java", "Hibernate", "Oracle", "Microservices"],       City = "Hyderabad", TotalExperienceYears = 6,  NoticePeriodDays = 30,  CurrentCtcLpa = 17m, IsOnBench = true,  AvailableFromDate = DateTime.Today },
    ];

    public Task<List<Employee>> GetAvailableEmployees(
        string skills, string location, int maxNoticePeriod)
    {
        var skillList = skills
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => s.ToLowerInvariant())
            .ToList();

        var results = StubPool
            .Where(e => e.IsOnBench)
            .Where(e => e.NoticePeriodDays <= maxNoticePeriod)
            .Where(e => string.IsNullOrWhiteSpace(location) ||
                        e.City.Equals(location.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(e => skillList.Count == 0 ||
                        skillList.Any(s => e.Skills.Any(es => es.ToLowerInvariant().Contains(s))))
            .ToList();

        return Task.FromResult(results);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Seeding;

public sealed class SystemConfigSeeder
{
    private const int DefaultAllocationCapPercent = 100;
    private const DayOfWeek DefaultTimesheetDeadlineDayOfWeek = DayOfWeek.Monday;
    private const int DefaultAmberThresholdPercent = 70;
    private const int DefaultRedThresholdPercent = 40;
    private const LlmProvider DefaultLlmProvider = LlmProvider.GEMINI;
    private const string DefaultLlmEndpoint = "https://generativelanguage.googleapis.com";
    private const string DefaultLlmModel = "gemini-flash-latest";
    private const string LlmApiKeyConfigPath = "Llm:DefaultApiKey";

    private readonly AppDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public SystemConfigSeeder(AppDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    public async Task<bool> SeedAsync(CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.SystemConfig
            .AnyAsync(c => c.Id == SystemConfiguration.SingletonId, cancellationToken);

        if (exists)
            return false;

        var apiKey = _configuration[LlmApiKeyConfigPath] ?? string.Empty;

        var config = new SystemConfiguration
        {
            Id = SystemConfiguration.SingletonId,
            AllocationCapPercent = DefaultAllocationCapPercent,
            TimesheetDeadlineDayOfWeek = DefaultTimesheetDeadlineDayOfWeek,
            ProjectHealthAmberThresholdPercent = DefaultAmberThresholdPercent,
            ProjectHealthRedThresholdPercent = DefaultRedThresholdPercent,
            LlmProvider = DefaultLlmProvider,
            LlmEndpoint = DefaultLlmEndpoint,
            LlmModel = DefaultLlmModel,
            LlmApiKey = apiKey,
            UpdatedAt = DateTime.UtcNow,
        };

        await _dbContext.SystemConfig.AddAsync(config, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Abstractions.Security;
using PRM.Application.Ai;
using PRM.Application.Email;
using PRM.Infrastructure.Ai;
using PRM.Infrastructure.Email;
using PRM.Infrastructure.Persistence;
using PRM.Infrastructure.Persistence.Repositories;
using PRM.Infrastructure.Security;
using PRM.Infrastructure.Seeding;

namespace PRM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        var emailSection = configuration.GetSection(EmailSettings.SectionName);
        services.Configure<EmailSettings>(emailSection);
        var emailSettings = emailSection.Get<EmailSettings>() ?? new EmailSettings();
        if (emailSettings.Enabled && !string.IsNullOrWhiteSpace(emailSettings.Host))
            services.AddScoped<IEmailSender, SmtpEmailSender>();
        else
            services.AddScoped<IEmailSender, NullEmailSender>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IEmployeeSkillRepository, EmployeeSkillRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IMilestoneRepository, MilestoneRepository>();
        services.AddScoped<IAllocationRepository, AllocationRepository>();
        services.AddScoped<ITimesheetRepository, TimesheetRepository>();
        services.AddScoped<IActivityTagRepository, ActivityTagRepository>();
        services.AddScoped<ISystemConfigRepository, SystemConfigRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        services.AddScoped<DefaultAdminSeeder>();
        services.AddScoped<SystemConfigSeeder>();
        services.AddScoped<ActivityTagSeeder>();

        services.AddHttpClient();
        services.AddScoped<ILlmClientFactory, LlmClientFactory>();

        return services;
    }
}

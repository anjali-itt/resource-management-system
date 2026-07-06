using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Configurations;

internal sealed class SystemConfigConfiguration : IEntityTypeConfiguration<SystemConfiguration>
{
    public void Configure(EntityTypeBuilder<SystemConfiguration> builder)
    {
        builder.ToTable("SystemConfig");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.TimesheetDeadlineDayOfWeek).HasConversion<int>();
        builder.Property(c => c.LlmProvider).HasConversion<int>();
        builder.Property(c => c.LlmEndpoint).HasMaxLength(255);
        builder.Property(c => c.LlmModel).HasMaxLength(100);
        builder.Property(c => c.LlmApiKey).HasMaxLength(255);
    }
}

using Aether.Crm.Domain.Models;
using Aether.Crm.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aether.Crm.Infrastructure.Configurations;

public class CrmProjectConfiguration
    : IEntityTypeConfiguration<CrmProject>
{
    public void Configure(EntityTypeBuilder<CrmProject> builder)
    {
        builder.Property(crmProject => crmProject.Id)
            .HasConversion(
                id => id.Value,
                value => CrmProjectId.Of(value)
            );

        builder
            .HasMany(p => p.Pages)
            .WithOne(p => p.CrmProject)
            .HasForeignKey(s => s.CrmProjectId);
    }
}

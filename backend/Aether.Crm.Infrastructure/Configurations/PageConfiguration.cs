using System.Runtime.CompilerServices;
using Aether.Crm.Domain.Models;
using Aether.Crm.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aether.Crm.Infrastructure.Configurations;

public class PageConfiguration
    : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> builder)
    {
        builder.Property(page => page.Id)
            .HasConversion(
                id => id.Value,
                value => PageId.Of(value)
            );

        builder.Property(page => page.CrmProjectId)
            .HasConversion(
                id => id.Value,
                value => CrmProjectId.Of(value)
            );

        builder
            .HasMany(p => p.Components)
            .WithOne(p => p.Page)
            .HasForeignKey(s => s.PageId);
    }
}

using Aether.Crm.Domain.Models;
using Aether.Crm.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aether.Crm.Infrastructure.Configurations;

public class PageComponentConfiguration
    : IEntityTypeConfiguration<PageComponent>
{
    public void Configure(EntityTypeBuilder<PageComponent> builder)
    {
        builder.Property(pageComp => pageComp.Id)
            .HasConversion(
                id => id.Value,
                value => PageComponentId.Of(value)
            );

        builder.Property(pageComp => pageComp.PageId)
            .HasConversion(
                id => id.Value,
                value => PageId.Of(value)
            );

        builder.Property(pageComp => pageComp.ComponentDefinitionId)
            .HasConversion(
                id => id.Value,
                value => ComponentDefinitionId.Of(value)
            );

        builder
            .HasOne(p => p.ComponentDefinition)
            .WithMany(p => p.PageComponents)
            .HasForeignKey(s => s.ComponentDefinitionId);
    }
}

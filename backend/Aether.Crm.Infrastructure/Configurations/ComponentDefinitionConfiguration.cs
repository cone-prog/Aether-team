using Aether.Crm.Domain.Models;
using Aether.Crm.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aether.Crm.Infrastructure.Configurations;

public class ComponentDefinitionConfiguration
    : IEntityTypeConfiguration<ComponentDefinition>
{
    public void Configure(EntityTypeBuilder<ComponentDefinition> builder)
    {
        builder.Property(comDefinition => comDefinition.Id)
            .HasConversion(
                id => id.Value,
                value => ComponentDefinitionId.Of(value)
            );
    }
}

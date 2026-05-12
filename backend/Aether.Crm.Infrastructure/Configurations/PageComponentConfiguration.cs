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
    }
}

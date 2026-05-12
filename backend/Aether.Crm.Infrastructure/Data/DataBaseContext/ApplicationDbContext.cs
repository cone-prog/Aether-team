using System.Reflection;
using Aether.Crm.Application.Data.DataBaseContext;
using Aether.Crm.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Aether.Crm.Infrastructure.Data.DataBaseContext;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public DbSet<CrmProject> CrmProjects => Set<CrmProject>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<PageComponent> PageComponents => Set<PageComponent>();
    public DbSet<PageTemplate> PageTemplates => Set<PageTemplate>();
    public DbSet<ComponentDefinition> ComponentDefinitions => Set<ComponentDefinition>();


    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());
    }
}
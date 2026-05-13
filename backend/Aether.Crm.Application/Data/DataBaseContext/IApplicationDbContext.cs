using Aether.Crm.Domain.Models;
using Microsoft.EntityFrameworkCore;
namespace Aether.Crm.Application.Data.DataBaseContext;

public interface IApplicationDbContext
{
    DbSet<CrmProject> CrmProjects { get; }
    DbSet<Page> Pages { get; }
    DbSet<PageComponent> PageComponents { get; }
    DbSet<PageTemplate> PageTemplates { get; }
    DbSet<ComponentDefinition> ComponentDefinitions { get; }
}

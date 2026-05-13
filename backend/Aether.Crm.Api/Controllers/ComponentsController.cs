using System.Data.Common;
using Aether.Crm.Application.Data.DataBaseContext;
using Aether.Crm.Application.Dtos;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Aether.Crm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComponentsController(IApplicationDbContext dbContext
    , IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ComponentDefinitionResponseDto>>> GetComponents()
    {
        var components = await dbContext.ComponentDefinitions
            .AsNoTracking()
            .Where(comp => comp.IsActive)
            .OrderBy(comp => comp.Category)
            .ThenBy(comp => comp.Name)
            .ToListAsync();

        var responce = mapper.Map<List<ComponentDefinitionResponseDto>>(components);
        return Ok(responce);
    }
}

using System.Net;
using System.Text.Json;
using Aether.Crm.Application.Dtos;
using Aether.Crm.Domain.Models;
using AutoMapper;

namespace Aether.Crm.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ComponentDefinition, ComponentDefinitionResponseDto>()
            .ForMember(
                dest => dest.Id,
                opt => opt.MapFrom(src => src.Id.Value))
            .ForMember(
                dest => dest.DefaultConfig,
                opt => opt.MapFrom(src => ParseJson(src.DefaultConfigJson, "{}")))
            .ForMember(
                dest => dest.DefaultDataSource,
                opt => opt.MapFrom(src => ParseJson(src.DefaultDataSourceJson, "{}")))
            .ForMember(
                dest => dest.DefaultLayout,
                opt => opt.MapFrom(src => ParseJson(src.DefaultLayoutJson, "{}")))
            .ForMember(
                dest => dest.DefaultStyles,
                opt => opt.MapFrom(src => ParseJson(src.DefaultStylesJson, "{}"))
            );
    }

    private static JsonElement ParseJson(string? json, string fallback)
    {
        var value = string.IsNullOrWhiteSpace(json) ? fallback : json;

        using var document = JsonDocument.Parse(value);

        return document.RootElement.Clone();
    }
}

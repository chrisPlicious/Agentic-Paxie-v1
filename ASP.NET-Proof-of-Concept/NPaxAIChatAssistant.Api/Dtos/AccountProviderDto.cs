using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record AccountProviderDto(
        [Required] string ApiKey, [Required] string ModelName
        , [Required] double Temperature
        , [Required] bool IsActive, [Required] string ServiceProvider
        ,  string? Endpoint, string? ApiVersion, [Required] ModelType ModelType);
    public sealed record AccountProviderResponse( 
        int Id, string ServiceProvider, string ModelName, double Temperature, bool IsImplemented, bool IsActive, ModelType ModelType);
    public sealed record AccountProviderUpdateDto(
        [Required] int Id, [Required] string ApiKey, [Required] string ModelName
        , [Required] double Temperature, [Required] bool IsImplemented
        , [Required] bool IsActive, [Required] string ServiceProvider
        , string? Endpoint, string? ApiVersion, ModelType ModelType);
    public sealed record AccountProviderUpdateImplementationDto( [Required] int Id, [Required] bool IsImplemented);
    public sealed record AccountProviderDeleteDto( [Required] int Id, [Required] bool IsActive);
}
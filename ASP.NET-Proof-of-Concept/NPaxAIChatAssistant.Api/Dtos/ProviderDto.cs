using System.ComponentModel.DataAnnotations;

namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record ProviderDto(
        [Required] string Name,
        [Required] bool isActive
    );

    public sealed record ProviderResponseDto(
        [Required] int Id,
        [Required] string Name,
        [Required] bool isActive
    );

    public sealed record ProviderUpdateDto (
        [Required] int Id,
        [Required] string Name,
        [Required] bool isActive
    );
}

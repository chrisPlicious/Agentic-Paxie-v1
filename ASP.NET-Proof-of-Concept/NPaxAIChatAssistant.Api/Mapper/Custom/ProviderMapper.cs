using NPaxAIChatAssistant.Api.Dtos;
using System.Runtime.CompilerServices;

namespace NPaxAIChatAssistant.Api.Mapper.Custom
{
    public static class ProviderMapper
    {
        public static IEnumerable<ProviderResponseDto> ConvertToDto(this IEnumerable<EFModels.ServiceProvider> data)
        {
            return data.Select( item => item.ConvertToDto());
        }

        public static ProviderResponseDto ConvertToDto(this EFModels.ServiceProvider data)
        {
            return new ProviderResponseDto(data.Id, data.Name, data.IsActive);
        }
    }
}


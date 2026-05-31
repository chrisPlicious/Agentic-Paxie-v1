using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;

namespace NPaxAIChatAssistant.Api.TokensGenerator
{
    public interface ITokenGenerator
    {
        string? GenerateToken(Admin user);
        string? GenerateToken(User user);
        string? GenerateToken(GuestTokenRequestDto request);
    }
}

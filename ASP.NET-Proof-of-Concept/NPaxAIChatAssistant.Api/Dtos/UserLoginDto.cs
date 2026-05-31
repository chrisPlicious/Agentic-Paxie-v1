namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record UserLoginDto(
            string UserName,
            string Password
        );
}
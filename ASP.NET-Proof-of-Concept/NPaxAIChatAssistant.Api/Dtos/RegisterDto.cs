namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record RegisterDto(
            string UserName,
            string Email,
            string Password,
            string FirstName,
            string LastName,
            DateTime CreateAt
        );
}

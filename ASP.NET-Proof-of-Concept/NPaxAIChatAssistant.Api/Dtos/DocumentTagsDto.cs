namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record DocumentTagsResponse(int Id, string TagName);
    public sealed record DocumentCreateRequest(string TagName, bool IsProductTag);
    public sealed record DocumentTagGetRequest(bool IsProductTag); 
}

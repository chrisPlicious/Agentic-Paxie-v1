using System.ComponentModel.DataAnnotations;

namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record JobOpeningsRequest([MinLength(2)] string JobTitle, [MinLength(2)]string JobDescription,
        [MinLength(2)]string JobRequirements, bool IsActive 
    );
}

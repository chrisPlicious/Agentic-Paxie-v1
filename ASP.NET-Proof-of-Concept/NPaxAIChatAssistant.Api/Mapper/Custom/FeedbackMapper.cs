using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Mapper.Custom
{
    public static class FeedbackMapper
    {
        public static FeedbackResponseDto ConvertToDto(this Feedback feedback)
        {
            return new FeedbackResponseDto(
                feedback.Id,
                feedback.QueryLogId,
                feedback.IsPositive,
                feedback.Comment,
                feedback.CreatedAt,
                feedback.UpdatedAt,
                feedback.QueryLog?.UserQuery,
                feedback.QueryLog?.AIResponse,
                feedback.QueryLog?.AnsweringModel
            );
        }

        public static IEnumerable<FeedbackResponseDto> ConvertToDto(this IEnumerable<Feedback> data)
        {
            return data.Select(f => f.ConvertToDto());
        }
    }
}
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.QueryLogsDto;

namespace NPaxAIChatAssistant.Api.Mapper.Custom
{
    public static class QueryLogsMapper
    {
        public static IEnumerable<QLogsDto> ConvertToDto(this IEnumerable<QueryLog> data)
        {
            return data.Select(q => new QLogsDto(
                q.Id,
                q.UserQuery,
                q.AIResponse,
                q.AnsweringModel,
                q.ReflectionModel,
                q.NodeStage,
                q.AnsweringTotalInputToken,
                q.AnsweringTotalOutputToken,
                q.ReflectionTotalInputToken,
                q.ReflectionTotalOutputToken,
                q.TotalProcessingTime,
                q.AnsweringTotalToolCalls,
                q.TimeStamp,
                q.ServiceProviderId,
                q.ReflectionProviderId));
        }
    }
}

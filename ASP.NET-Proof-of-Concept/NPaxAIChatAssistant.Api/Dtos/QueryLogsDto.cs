namespace NPaxAIChatAssistant.Api.QueryLogsDto
{
    public sealed record QLogsDto(
        int Id,
        string UserQuery,
        string AIResponse,
        string AnsweringModel,
        string ReflectionModel,
        string NodeStage,
        double AnsweringTotalInputToken,
        double AnsweringTotalOutputToken,
        double ReflectionTotalInputToken,
        double ReflectionTotalOutputToken,
        double TotalProcessingTime,
        double AnsweringTotalToolCalls,
        DateTime TimeStamp,
        int? ServiceProviderId,
        int? ReflectionProviderId
    );

}


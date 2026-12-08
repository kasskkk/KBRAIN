namespace KBRAIN.Api.Contracts
{
    public record AskRequest(string Question, List<ChatHistoryItem>? History = null);
}

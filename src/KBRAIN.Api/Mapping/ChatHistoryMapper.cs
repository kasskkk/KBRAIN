using KBRAIN.Api.Contracts;
using Microsoft.Extensions.AI;

namespace KBRAIN.Api.Mapping
{
    public static class ChatHistoryMapper
    {
        public static IReadOnlyList<ChatMessage> ToChatMessages(IEnumerable<ChatHistoryItem>? history)
        {
            if (history is null)
            {
                return [];
            }

            var messages = new List<ChatMessage>();

            foreach (var message in history)
            {
                if (string.IsNullOrWhiteSpace(message.Content))
                {
                    continue;
                }

                ChatRole? role = message.Role?.ToLowerInvariant() switch
                {
                    "user" => ChatRole.User,
                    "assistant" => ChatRole.Assistant,
                    _ => null,
                };

                if (role is null)
                {
                    continue;
                }

                messages.Add(new ChatMessage(role.Value, message.Content));
            }

            return messages;
        }
    }
}

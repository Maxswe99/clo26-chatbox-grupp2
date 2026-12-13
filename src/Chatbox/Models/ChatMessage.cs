namespace Chatbox.Models;

/// <summary>Rollerna som en chatt-API förstår. Historiken är en lista av meddelanden med de här rollerna.</summary>
public static class ChatRoles
{
    public const string System = "system";
    public const string User = "user";
    public const string Assistant = "assistant";
}

/// <summary>Ett meddelande i historiken. Hela samtalet är en lista av dem, och hela listan skickas vid varje anrop.</summary>
public sealed record ChatMessage(string Role, string Content)
{
    public static ChatMessage System(string content) => new(ChatRoles.System, content);
    public static ChatMessage User(string content) => new(ChatRoles.User, content);
    public static ChatMessage Assistant(string content) => new(ChatRoles.Assistant, content);
}

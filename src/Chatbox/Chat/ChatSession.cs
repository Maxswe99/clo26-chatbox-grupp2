using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Hanterar samtalet och sparar historiken.
/// </summary>
public sealed class ChatSession
{
    private readonly IChatClient _client;
    public static readonly ChatMessage WorkshopFacts = ChatMessage.System(
        "Fakta om verkstaden: den ligger på Nordpolen, åtta renar drar tomtens släde " +
        "och hundratals tomtenissar hjälper tomten med klappar till barn jorden runt.");
    
    public static readonly ChatMessage SantaPrompt = ChatMessage.System(
        "Du är tomten. Svara vänligt, varmt och med en lekfull, julig ton. Håll svaren tydliga och hjälpsamma.");

    private readonly List<ChatMessage> _history = new() { SantaPrompt, WorkshopFacts };

    public ChatSession(IChatClient client) => _client = client;

    public void StartNewConversation()
    {
        _history.Clear();
        _history.Add(SantaPrompt);
        _history.Add(WorkshopFacts);
    }

    public async Task<ChatReply> AskAsync(
        string userText,
        CancellationToken cancellationToken = default)
    {
        var message = ChatMessage.User(userText);

        var history = new List<ChatMessage>(_history);
        history.Add(message);

        ChatReply reply = await _client.SendAsync(
            history, cancellationToken);

        _history.Add(message);
        _history.Add(ChatMessage.Assistant(reply.Text));

        return reply;
    }
}
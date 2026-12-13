using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// En låtsasklient som svarar med färdiga texter, utan nätverk och utan nyckel.
/// Använd den för att köra appen innan ni har en riktig nyckel. I era tester ska ni hellre skapa en mock
/// med NSubstitute, så att ni själva bestämmer vad som händer i varje test.
/// </summary>
public sealed class FakeChatClient : IChatClient
{
    private static readonly string[] DefaultReplies =
    [
        "Ho ho ho! Det här är ett låtsassvar från den falska klienten.",
        "Renarna är pigga i dag, men det här är fortfarande en låtsasklient.",
    ];

    private readonly string[] _replies;
    private int _next;

    public FakeChatClient(params string[] replies) => _replies = replies.Length > 0 ? replies : DefaultReplies;

    /// <summary>Det senaste som skickades in, så att ett test kan kontrollera historiken.</summary>
    public IReadOnlyList<ChatMessage> LastHistory { get; private set; } = [];

    public Task<ChatReply> SendAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default)
    {
        // En kopia, eftersom anroparen kan fortsätta ändra sin lista efteråt.
        LastHistory = history.ToList();
        string text = _replies[_next % _replies.Length];
        _next++;
        return Task.FromResult(new ChatReply(text, "stop"));
    }
}

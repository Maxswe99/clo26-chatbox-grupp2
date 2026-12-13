using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Det enda som resten av appen känner till om en chatt-leverantör. Bakom interfacet kan det vara
/// OpenRouter, 1minAI, en lokal modell eller en falsk klient i ett test.
/// </summary>
public interface IChatClient
{
    /// <summary>Skickar hela historiken och ger tillbaka svaret. Kastar <see cref="ChatException"/> om något går fel.</summary>
    Task<ChatReply> SendAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default);
}

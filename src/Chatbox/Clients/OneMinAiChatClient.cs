using System.Net.Http.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Pratar med 1minAI. Den här klassen är HELT färdig, och den är ett exempel på en adapter: 1minAI har en helt annan
/// form än OpenRouter (egen slutpunkt, egen nyckelrubrik och ett eget svar), men resten av appen ser bara
/// <see cref="IChatClient"/>. Det är därför interfacet finns.
/// </summary>
/// <remarks>
/// Provkört mot den riktiga tjänsten 2026-12-13 (anrop, svar, fel nyckel och fel modell). Felformatet skiljer sig från dokumentationen.
/// 1minAI dokumenterar ingen lista av meddelanden och ingen systemroll, så historiken plattas ut till en enda text.
/// </remarks>
public sealed class OneMinAiChatClient : IChatClient
{
    public const string DefaultModel = "gpt-4o-mini";

    private static readonly Uri Endpoint = new("https://api.1min.ai/api/chat-with-ai");

    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public OneMinAiChatClient(HttpClient http, string apiKey, string model = DefaultModel)
    {
        _http = http;
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<ChatReply> SendAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            type = "UNIFY_CHAT_WITH_AI",
            model = _model,
            promptObject = new { prompt = OneMinAiPrompt.Flatten(history) },
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint) { Content = JsonContent.Create(payload) };
        request.Headers.Add("API-KEY", _apiKey);

        try
        {
            using HttpResponseMessage response = await _http.SendAsync(request, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            return OneMinAiResponseParser.Parse((int)response.StatusCode, body);
        }
        catch (HttpRequestException ex)
        {
            throw new ChatException("Kunde inte nå 1minAI. Kontrollera nätverket och försök igen.", inner: ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ChatException("1minAI svarade inte i tid. Försök igen.", inner: ex);
        }
    }
}

using System.Net.Http.Headers;
using System.Net.Http.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Pratar med OpenRouter. ANROPET är färdigt: den här klassen bygger förfrågan och skickar den.
/// Att TOLKA svaret är er uppgift (slice 1): se <see cref="OpenRouterResponseParser"/>.
/// </summary>
public sealed class OpenRouterChatClient : IChatClient
{
    /// <summary>En gratismodell, så att ingen kredit förbrukas i onödan. OpenRouter väljer en gratismodell åt er.</summary>
    public const string DefaultModel = "openrouter/free";

    private static readonly Uri Endpoint = new("https://openrouter.ai/api/v1/chat/completions");

    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public OpenRouterChatClient(HttpClient http, string apiKey, string model = DefaultModel)
    {
        _http = http;
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<ChatReply> SendAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            model = _model,
            messages = history.Select(m => new { role = m.Role, content = m.Content }).ToList(),
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint) { Content = JsonContent.Create(payload) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

        try
        {
            using HttpResponseMessage response = await _http.SendAsync(request, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);

            // Från och med här är det ert ansvar att tolka svaret rätt, oavsett statuskod.
            return OpenRouterResponseParser.Parse((int)response.StatusCode, body);
        }
        catch (HttpRequestException ex)
        {
            throw new ChatException("Kunde inte nå OpenRouter. Kontrollera nätverket och försök igen.", inner: ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient kastar TaskCanceledException när tiden tar slut, inte bara när någon avbryter.
            throw new ChatException("OpenRouter svarade inte i tid. Försök igen.", inner: ex);
        }
    }
}

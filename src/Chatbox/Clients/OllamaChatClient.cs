using System.Net.Http.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Pratar med en lokal modell via Ollama (http://localhost:11434). Ingen nyckel och inga pengar, men ni måste
/// ha Ollama installerat och en modell hämtad (se README). Färdig kod, som exempel på en tredje adapter.
/// </summary>
public sealed class OllamaChatClient : IChatClient
{
    public const string DefaultModel = "llama3.2";

    private static readonly Uri Endpoint = new("http://localhost:11434/api/chat");

    private readonly HttpClient _http;
    private readonly string _model;

    public OllamaChatClient(HttpClient http, string model = DefaultModel)
    {
        _http = http;
        _model = model;
    }

    public async Task<ChatReply> SendAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            model = _model,
            messages = history.Select(m => new { role = m.Role, content = m.Content }).ToList(),
            stream = false, // Ollama strömmar svaret som standard. Vi vill ha ett enda svar.
        };

        try
        {
            using HttpResponseMessage response = await _http.PostAsJsonAsync(Endpoint, payload, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            return OllamaResponseParser.Parse((int)response.StatusCode, body);
        }
        catch (HttpRequestException ex)
        {
            throw new ChatException("Kunde inte nå Ollama på localhost:11434. Är Ollama igång?", inner: ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ChatException("Ollama svarade inte i tid. Första svaret kan ta en stund när modellen laddas.", inner: ex);
        }
    }
}

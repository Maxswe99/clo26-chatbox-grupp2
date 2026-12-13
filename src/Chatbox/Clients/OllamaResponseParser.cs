using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar svaret från Ollama (färdig kod). Texten ligger i <c>message.content</c>. Obs: felet är en vanlig TEXT
/// här (<c>{"error":"model 'x' not found"}</c>), till skillnad från OpenRouter där felet är ett objekt.
/// </summary>
public static class OllamaResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        JsonElement root;
        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            root = document.RootElement.Clone();
        }
        catch (JsonException ex)
        {
            throw new ChatException("Svaret från Ollama gick inte att läsa.", statusCode, inner: ex);
        }

        if (root.TryGetProperty("error", out JsonElement error))
        {
            throw new ChatException($"Ollama svarade med fel: {error.GetString()}", statusCode);
        }

        if (statusCode != 200
            || !root.TryGetProperty("message", out JsonElement message)
            || !message.TryGetProperty("content", out JsonElement content)
            || string.IsNullOrWhiteSpace(content.GetString()))
        {
            throw new ChatException($"Ollama skickade inget användbart svar (statuskod {statusCode}).", statusCode);
        }

        string? reason = root.TryGetProperty("done_reason", out JsonElement r) ? r.GetString() : null;
        return new ChatReply(content.GetString()!.Trim(), reason);
    }
}

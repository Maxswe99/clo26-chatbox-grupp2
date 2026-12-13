using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar svaret från 1minAI (färdig kod). Jämför med <see cref="OpenRouterResponseParser"/>: samma resultat,
/// en helt annan JSON. Texten ligger i <c>aiRecord.aiRecordDetail.resultObject</c>, som är en lista med texter.
/// </summary>
public static class OneMinAiResponseParser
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
            throw new ChatException("Svaret från 1minAI gick inte att läsa.", statusCode, inner: ex);
        }

        if (statusCode != 200 || root.TryGetProperty("error", out _) || root.TryGetProperty("errorCode", out _))
        {
            throw ErrorFrom(root, statusCode);
        }

        if (!root.TryGetProperty("aiRecord", out JsonElement record))
        {
            throw new ChatException("Svaret från 1minAI saknade ett resultat.", statusCode);
        }

        string? status = record.TryGetProperty("status", out JsonElement s) ? s.GetString() : null;
        if (status is not null && status != "SUCCESS")
        {
            throw FailureFrom(record, status, statusCode);
        }

        string text = ReadResultText(record);
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ChatException("1minAI skickade ett tomt svar.", statusCode);
        }

        return new ChatReply(text.Trim(), "stop");
    }

    /// <summary>
    /// Provkört 2026-12-13: ett fel kan komma med HTTP 200. Då är status "FAILURE" och resultObject är ett OBJEKT
    /// med <c>code</c> och <c>message</c> i stället för en lista med text.
    /// </summary>
    private static ChatException FailureFrom(JsonElement record, string status, int statusCode)
    {
        if (record.TryGetProperty("aiRecordDetail", out JsonElement detail)
            && detail.TryGetProperty("resultObject", out JsonElement result)
            && result.ValueKind == JsonValueKind.Object)
        {
            string? code = result.TryGetProperty("code", out JsonElement c) ? c.GetString() : status;
            string message = result.TryGetProperty("message", out JsonElement m) ? m.GetString() ?? "" : "";
            return new ChatException($"1minAI misslyckades med att svara: {message}", statusCode, code);
        }

        return new ChatException($"1minAI misslyckades med att svara (status {status}).", statusCode, status);
    }

    private static string ReadResultText(JsonElement record)
    {
        if (!record.TryGetProperty("aiRecordDetail", out JsonElement detail)
            || !detail.TryGetProperty("resultObject", out JsonElement result)
            || result.ValueKind != JsonValueKind.Array)
        {
            return "";
        }

        return string.Join("\n", result.EnumerateArray().Select(part => part.GetString() ?? ""));
    }

    private static ChatException ErrorFrom(JsonElement root, int statusCode)
    {
        // Provkört 2026-12-13: ett fel är platt, {"errorCode":"UNSUPPORTED_MODEL","message":"..."}.
        // Dokumentationen visar ett annat format, {"error":{"code":"...","message":"..."}}, så båda hanteras.
        if (root.TryGetProperty("errorCode", out JsonElement flatCode))
        {
            string flatMessage = root.TryGetProperty("message", out JsonElement fm) ? fm.GetString() ?? "" : "";
            return new ChatException($"1minAI svarade med fel: {flatMessage}", statusCode, flatCode.GetString());
        }

        if (root.TryGetProperty("error", out JsonElement error) && error.ValueKind == JsonValueKind.Object)
        {
            string? code = error.TryGetProperty("code", out JsonElement c) ? c.GetString() : null;
            string message = error.TryGetProperty("message", out JsonElement m) ? m.GetString() ?? "" : "";
            return new ChatException($"1minAI svarade med fel: {message}", statusCode, code);
        }

        return new ChatException($"1minAI svarade med fel (statuskod {statusCode}).", statusCode);
    }
}

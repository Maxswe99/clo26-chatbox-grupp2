namespace Chatbox.Models;

/// <summary>
/// Ett tydligt fel från en chatt-leverantör. Appen visar meddelandet för användaren i stället för att krascha
/// eller visa ett tomt svar.
/// </summary>
public sealed class ChatException : Exception
{
    public ChatException(string message, int? statusCode = null, string? code = null, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
        Code = code;
    }

    /// <summary>HTTP-statuskoden, om felet kom från ett svar.</summary>
    public int? StatusCode { get; }

    /// <summary>Leverantörens egen felkod, om den finns. Hos OpenRouter kan den vara både ett tal och en text.</summary>
    public string? Code { get; }
}

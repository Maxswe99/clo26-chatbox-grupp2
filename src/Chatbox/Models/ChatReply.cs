namespace Chatbox.Models;

/// <summary>
/// Svaret på ett anrop, i samma form oavsett vilken leverantör som svarade.
/// Varje klient översätter sin leverantörs egen JSON till det här.
/// </summary>
/// <param name="Text">Det tomten svarade.</param>
/// <param name="FinishReason">Varför svaret tog slut (till exempel "stop"), om leverantören berättar det.</param>
public sealed record ChatReply(string Text, string? FinishReason = null);

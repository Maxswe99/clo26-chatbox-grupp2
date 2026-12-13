using System.Text;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// 1minAI tar emot en enda text (prompt), inte en lista av meddelanden. Den här klassen gör om historiken till en text
/// där instruktionerna kommer först, sedan samtalet, och sist uppmaningen att svara på den senaste frågan.
/// </summary>
public static class OneMinAiPrompt
{
    public static string Flatten(IReadOnlyList<ChatMessage> history)
    {
        var text = new StringBuilder();

        var instructions = history.Where(m => m.Role == ChatRoles.System).Select(m => m.Content).ToList();
        if (instructions.Count > 0)
        {
            text.AppendLine("Instruktioner och fakta du ska följa:");
            instructions.ForEach(i => text.AppendLine(i));
            text.AppendLine();
        }

        text.AppendLine("Samtalet hittills:");
        foreach (ChatMessage message in history.Where(m => m.Role != ChatRoles.System))
        {
            string speaker = message.Role == ChatRoles.Assistant ? "Assistent" : "Användare";
            text.AppendLine($"{speaker}: {message.Content}");
        }

        text.AppendLine();
        text.Append("Svara som assistenten på den senaste frågan.");
        return text.ToString();
    }
}

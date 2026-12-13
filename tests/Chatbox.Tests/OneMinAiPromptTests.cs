using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Tests;

/// <summary>EXEMPEL: 1minAI tar en enda text, så historiken plattas ut. Testet kontrollerar ordningen.</summary>
public class OneMinAiPromptTests
{
    [Fact]
    public void Flatten_PutsInstructionsFirstAndQuestionLast()
    {
        var history = new List<ChatMessage>
        {
            ChatMessage.System("Du är tomten."),
            ChatMessage.User("Hej"),
            ChatMessage.Assistant("Ho ho ho!"),
            ChatMessage.User("Vad heter renen?"),
        };

        string text = OneMinAiPrompt.Flatten(history);

        Assert.True(text.IndexOf("Du är tomten.") < text.IndexOf("Användare: Hej"));
        Assert.True(text.IndexOf("Användare: Vad heter renen?") < text.IndexOf("Svara som assistenten"));
    }
}

using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Tests;

/// <summary>EXEMPEL: FakeChatClient är en handskriven låtsasklient. Jämför med NSubstitute-mocken i ChatSessionTests.</summary>
public class FakeChatClientTests
{
    [Fact]
    public async Task SendAsync_RemembersWhatWasSent()
    {
        var fake = new FakeChatClient("Ho ho ho!");
        var history = new List<ChatMessage> { ChatMessage.User("Hej") };

        ChatReply reply = await fake.SendAsync(history);
        history.Add(ChatMessage.User("Senare"));

        Assert.Equal("Ho ho ho!", reply.Text);
        Assert.Single(fake.LastHistory); // en kopia: den ändras inte av att listan växer efteråt
    }
}

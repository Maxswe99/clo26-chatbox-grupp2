using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using NSubstitute;

namespace Chatbox.Tests;

/// <summary>
/// SLICE 3–6: era tester av ChatSession. Här är det en MOCK av IChatClient som gäller, inte ett riktigt anrop.
/// Då kan ni bestämma exakt vad "leverantören" svarar, och kontrollera exakt vad ChatSession skickade.
/// Testa aldrig VAD AI:n svarar. Det är olika varje gång. Testa det er kod gör.
/// </summary>
public class ChatSessionTests
{
    // EXEMPEL: så här skapar ni en mock med NSubstitute. Det här testet är grönt.
    [Fact]
    public async Task AskAsync_ReturnsTheClientsReply()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client);

        ChatReply reply = await session.AskAsync("Hej tomten");

        Assert.Equal("Ho ho ho!", reply.Text);
    }

    [Fact]
    public async Task AskAsync_SendsEntireConversationHistory()
    {
        IChatClient client = Substitute.For<IChatClient>();

        client.SendAsync(
            Arg.Any<IReadOnlyList<ChatMessage>>(),
            Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Ho ho ho!"));

        var session = new ChatSession(client);

        await session.AskAsync("Hej tomten");
        await session.AskAsync("Vad heter du?");

        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h =>
                h.Count == 5 &&
                h[0] == ChatSession.SantaPrompt &&
                h[1] == ChatSession.WorkshopFacts &&
                h[2] == ChatMessage.User("Hej tomten") &&
                h[3] == ChatMessage.Assistant("Ho ho ho!") &&
                h[4] == ChatMessage.User("Vad heter du?")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AskAsync_FirstQuestion_SendsWorkshopFactsFirst()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(),
            Arg.Any<CancellationToken>()).Returns(new ChatReply("Ho ho ho!"));

        var session = new ChatSession(client);

        await session.AskAsync("Hej tomten!");

        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h => 
                h.Count == 3 &&
                h[0] == ChatSession.SantaPrompt && 
                h[1] == ChatSession.WorkshopFacts && 
                h[2] == ChatMessage.User("Hej tomten!")), 
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartNewConversation_ClearsPreviousMessagesAndKeepsWorkshopFacts()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(),
            Arg.Any<CancellationToken>()).Returns(new ChatReply("Ho ho ho!"));

        var session = new ChatSession(client);

        await session.AskAsync("Jag heter Kim");
        session.StartNewConversation();
        await session.AskAsync("Vad vet du om verkstaden?");

        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h =>
                h.Count == 3 &&
                h[0] == ChatSession.SantaPrompt &&
                h[1] == ChatSession.WorkshopFacts &&
                h[2] == ChatMessage.User("Vad vet du om verkstaden?")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AskAsync_FirstQuestion_SendsPromptFactsAndQuestionInOrder()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(),
                Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Ho ho ho!"));

        var session = new ChatSession(client);
        await session.AskAsync("Hej tomten");
        
        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h =>
                h.Count == 3 &&
                h[0] == ChatSession.SantaPrompt &&
                h[1] == ChatSession.WorkshopFacts &&  
                h[2] == ChatMessage.User("Hej tomten")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AskAsync_WhenClientThrows_DoesNotKeepTheUnansweredQuestion()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns<ChatReply>(_ => throw new ChatException("Fel nyckel"),
                                  _ => new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client);

        await Assert.ThrowsAsync<ChatException>(() => session.AskAsync("Hej tomten"));
        await session.AskAsync("Hej igen");

        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h =>
                h.Count == 3 &&
                h[0] == ChatSession.SantaPrompt &&
                h[1] == ChatSession.WorkshopFacts &&
                h[2] == ChatMessage.User("Hej igen")),
            Arg.Any<CancellationToken>());
    }
}
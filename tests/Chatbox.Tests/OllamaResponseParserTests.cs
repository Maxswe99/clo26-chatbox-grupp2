using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Tests;

/// <summary>EXEMPEL: gröna tester av den färdiga Ollama-parsern.</summary>
public class OllamaResponseParserTests
{
    [Fact]
    public void Parse_OkResponse_ReturnsTheText()
    {
        ChatReply reply = OllamaResponseParser.Parse(200, TestFiles.Read("ollama_ok.json"));

        Assert.Equal("Ho ho ho! Välkommen till Nordpolen.", reply.Text);
        Assert.Equal("stop", reply.FinishReason);
    }

    [Fact]
    public void Parse_UnknownModel_ThrowsChatExceptionWithTheMessage()
    {
        var ex = Assert.Throws<ChatException>(() => OllamaResponseParser.Parse(404, TestFiles.Read("ollama_error_404.json")));

        Assert.Contains("llama9", ex.Message);
    }
}

using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Tests;

/// <summary>EXEMPEL: så här ser tester av en parser ut. De här är gröna från start. Era egna ligger i OpenRouterResponseParserTests.</summary>
public class OneMinAiResponseParserTests
{
    [Fact]
    public void Parse_OkResponse_ReturnsTheText()
    {
        string body = TestFiles.Read("oneminai_ok.json");

        ChatReply reply = OneMinAiResponseParser.Parse(200, body);

        Assert.Equal("Ho, ho, ho! Hej där! Vad kan jag hjälpa dig med idag?", reply.Text);
    }

    [Fact]
    public void Parse_Unauthorized_ThrowsChatExceptionWithCode()
    {
        string body = TestFiles.Read("oneminai_error_401.json");

        var ex = Assert.Throws<ChatException>(() => OneMinAiResponseParser.Parse(401, body));

        Assert.Equal(401, ex.StatusCode);
        Assert.Equal("INVALID_API_KEY", ex.Code);
    }

    [Fact]
    public void Parse_UnsupportedModel_KeepsTheProvidersMessage()
    {
        string body = TestFiles.Read("oneminai_error_400_model.json");

        var ex = Assert.Throws<ChatException>(() => OneMinAiResponseParser.Parse(400, body));

        Assert.Equal("UNSUPPORTED_MODEL", ex.Code);
        Assert.Contains("no-such-model-xyz", ex.Message);
    }

    [Fact]
    public void Parse_FailureWithHttp200_ThrowsChatExceptionWithTheMessage()
    {
        // Ett fel som kommer med statuskod 200. Det går inte att lita på statuskoden ensam.
        string body = TestFiles.Read("oneminai_error_200_failure.json");

        var ex = Assert.Throws<ChatException>(() => OneMinAiResponseParser.Parse(200, body));

        Assert.Equal("REPLICATE_SERVICE_UNEXPECTED_ERROR", ex.Code);
        Assert.Contains("try again", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_NotJson_ThrowsChatException()
    {
        Assert.Throws<ChatException>(() => OneMinAiResponseParser.Parse(502, "<html>Bad gateway</html>"));
    }
}

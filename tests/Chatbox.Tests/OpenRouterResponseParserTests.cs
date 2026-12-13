using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Tests;

/// <summary>
/// SLICE 1: era tester för att tolka OpenRouters svar. Skriv testet FÖRST (rött), sedan koden (grönt).
/// Ett grönt exempel finns nedan. Skriv ett test per felform, med filerna i TestData/openrouter_*.json. De blir röda först.
/// </summary>
public class OpenRouterResponseParserTests
{
    // EXEMPEL: det lyckade svaret. Det här testet är grönt, eftersom parsern klarar det lyckade fallet.
    [Fact]
    public void Parse_OkResponse_ReturnsTheText()
    {
        string body = TestFiles.Read("openrouter_ok.json");

        ChatReply reply = OpenRouterResponseParser.Parse(200, body);

        Assert.Equal("Ho ho ho! Renarna mår utmärkt, tack för att du frågar.", reply.Text);
    }

    // De fyra formerna står i UPPGIFT.md. Skriv ett test för var och en, plus två egna: inte JSON, och tom text.
    // TODO: openrouter_error_401.json  (fel före något hänt: statuskod som inte är 200)
    // TODO: openrouter_error_200.json  (statuskod 200, men en "error" högst upp och inga "choices")
    // TODO: openrouter_error_mid.json  (halva svaret kom, finish_reason "error"). Ska det bli ett svar eller ett fel? Besluta och motivera i README.
    // TODO: något som inte är JSON alls, och ett svar med tom text
}

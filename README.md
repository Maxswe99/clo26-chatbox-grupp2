# Tomtens automagiska chatbox

> **Börja med `START_HAR.md`.** Där står vad uppgiften är och exakt vad ni ska göra och lämna in.

Det här är startrepot. Läs `START_HAR.md` först, och `UPPGIFT.md` för kraven. Den här filen är **er** README: byt ut texten under "Er README" när ni är igång.

## Kom igång

Kräver .NET 10 SDK.

```bash
dotnet build            # ska ge 0 fel och 0 varningar
dotnet test             # alla ska vara gröna
dotnet run --project src/Chatbox
```

Appen startar med `FakeChatClient`, som svarar med färdiga texter. Ingen nyckel och inget nätverk behövs. Chatten **fungerar redan**, men den har inget minne
och är ingen tomte än. Det är det ni ska ändra.

## Välj leverantör

Se `LEVERANTORER.md` för hur ni registrerar er, hittar gratismodeller och får mer tokens.

Styrs av `CHAT_PROVIDER` (miljövariabel eller user-secret): `fake` (standard), `ollama`, `openrouter` eller `1minai`.
Modellen styrs av `CHAT_MODEL`, men har en vettig standard.

### Nyckeln (OpenRouter och 1minAI)

Nyckeln får **aldrig** stå i koden, i repot eller i zippen. Använd user-secrets:

```bash
dotnet user-secrets set "OPENROUTER_API_KEY" "<nyckeln>" --project src/Chatbox
dotnet user-secrets set "CHAT_PROVIDER" "openrouter" --project src/Chatbox
```

Eller en miljövariabel för en körning: `CHAT_PROVIDER=openrouter OPENROUTER_API_KEY=... dotnet run --project src/Chatbox`.
För 1minAI heter nyckeln `ONEMINAI_API_KEY`. Läckte nyckeln: säg till Marcus direkt, den spärras och byts.

### OpenRouter

Standardmodell: `openrouter/free`, som väljer en gratismodell åt er. Gratis har en gräns per minut, så ni får 429 ibland. Det är
en av formerna ni ska hantera. Nyckeln har en kreditgräns och slutar gälla torsdag 7 jan.

### Ollama (lokalt, gratis)

Installera Ollama (https://ollama.com), kör `ollama pull llama3.2` och sedan `CHAT_PROVIDER=ollama`. Första svaret kan ta en stund.

### 1minAI

Standardmodell: `gpt-4o-mini`. Klienten är **provkörd mot den riktiga tjänsten** 2026-12-13. 1minAI tar en enda text, så historiken plattas ut
(`OneMinAiPrompt`). Alla modeller finns inte för chatten: `gpt-4.1-nano` gav till exempel `UNSUPPORTED_MODEL`. `gpt-4.1-mini` är provat och fungerar. Flera andra id:n (till exempel `deepseek-chat`, `gemini-2.5-flash` och `gpt-5-nano`) stöds inte. Får ni det felet, prova `gpt-4o-mini`.
En modell kan också svara med HTTP 200 men `status: FAILURE`, så kontrollera alltid `status`, inte bara statuskoden.
Felsvaret ser ut som `{"errorCode":"...","message":"..."}`, trots att dokumentationen visar något annat.

## Så ser koden ut

```mermaid
classDiagram
    class IChatClient { <<interface>> +SendAsync(history) ChatReply }
    class ChatSession { +AskAsync(text) ChatReply }
    class OpenRouterChatClient
    class OneMinAiChatClient
    class OllamaChatClient
    class FakeChatClient
    ChatSession --> IChatClient
    IChatClient <|.. OpenRouterChatClient
    IChatClient <|.. OneMinAiChatClient
    IChatClient <|.. OllamaChatClient
    IChatClient <|.. FakeChatClient
```

`ChatSession` känner bara till `IChatClient`. Därför kan ni testa den med en mock, utan nätverk.

## Det som ska bort när ni är klara

alla `TODO` och `Skip` i koden och testerna, och den här texten.

---

## Er README

*Byt ut allt ovanför den här raden mot er egen README. Den ska innehålla:*

1. **Vad appen gör och hur man startar den** (steg för steg, för någon som aldrig sett den).
2. **Klassdiagram** (Mermaid), valfritt. Det behövs inte i den här kursen, men det kan hjälpa er att förklara.
3. **Beslut:** minst tre beslut ni tog och varför (till exempel: vad händer när svaret slutar mitt i, hur lång får historiken vara).
4. **Data och GDPR:** vad skickas till leverantören, vad sparas och var, och varför det är okej. Vad hade varit fel att skicka?
5. **Testning:** vad ni testar, vad ni *inte* testar och varför (AI:ns svar), och hur mocken används.
6. **Refaktorering:** minst två före/efter (VG).
7. **Testtäckning och automatisering** (VG): resultat, tolkning och vad ni ändrade.
8. **Vem gjorde vad:** pekar på `GRUPP.md`.
9. **AI-deklaration:** tabell med verktyg, berörda delar och vad som ändrats. Använde ni ingen AI: skriv det.

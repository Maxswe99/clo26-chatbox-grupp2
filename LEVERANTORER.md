# Hitta och använda en AI-leverantör

Ni behöver bara **en** leverantör för att komma i mål. Börja med `fake` tills ni har en nyckel, och byt sedan.

## OpenRouter

### Registrera dig

1. Gå till https://openrouter.ai och välj **Sign in**. Logga in med Google eller GitHub.
2. Du behöver inget kort för att prova gratismodeller.
3. Nyckel: **Settings, Keys, Create Key** (menynamnen kan ha ändrats). Kopiera nyckeln direkt, den visas bara en gång.
4. Lägg den i user-secrets (se `README.md`, "Nyckeln"). Aldrig i koden, i repot eller i chatten.

Ni får också en gemensam gruppnyckel av Marcus per mejl. Den har en kreditgräns och slutar gälla torsdag 7 jan.

### Hitta gratis modeller

- **Enklast:** använd modellen `openrouter/free`. OpenRouter väljer då en gratismodell åt dig. Det är standard i startrepot.
  Svaret berättar i fältet `model` vilken modell som faktiskt svarade. Den kan alltså vara olika från gång till gång.
- **Välja själv:** gå till https://openrouter.ai/models och sök på `free`, eller filtrera på pris noll. Gratismodeller har ett id som slutar på `:free`,
  till exempel `provider/modellnamn:free`. Kopiera id:t och sätt det som `CHAT_MODEL` (user-secrets eller miljövariabel).
- **Från koden:** `GET https://openrouter.ai/api/v1/models` listar alla modeller. Gratis har pris 0.
- **Välj en modell som kan svenska** och som svarar snabbt. Prova två eller tre och jämför. Skriv i README vilken ni valde och varför.

Håll er till `openrouter/free` och `:free`. Väljer ni en modell utan `:free` kostar varje anrop pengar från gruppens kredit.

### Gränser du kommer att stöta på

- **20 anrop per minut** på alla gratismodeller. Går ni över får ni **429**. Det är en av de fyra formerna ni ska hantera, inte ett fel hos er.
- **Antal anrop per dag** beror på kontot. Utan köpta credits är det lågt (50 per dag enligt OpenRouters dokumentation), med minst 10 dollar köpta credits högre (1000 per dag).
  Räknaren nollställs vid midnatt UTC, och misslyckade anrop räknas också.
  Gränsen gäller **kontot**, inte nyckeln. Delar flera grupper konto delar de på samma dagsgräns. Det är en bra anledning att testa mot `fake` och mocks och
  bara köra riktiga anrop när ni behöver, och en bra anledning till att testerna inte får anropa nätverket.
- **Ingen vänvärvning:** OpenRouter har inget program där man får credits för att bjuda in andra (kontrollerat 2026-12-13). Ska ni ha mer, använd en annan leverantör.

## 1minAI

### Registrera dig

1. Gå till https://1min.ai och skapa ett konto.
2. Nyckel: öppna menyn med ditt namn, välj **API** och skapa en egen nyckel där.
3. Marcus delar ibland ut en nyckel till sitt eget 1minAI-konto så att ni kan komma igång direkt, och det är okej att använda upp den. Ni får den privat, aldrig i chatten eller repot.
4. Nyckeln heter `ONEMINAI_API_KEY` hos oss. Samma regler: aldrig i koden eller repot.

### Skaffa ett eget konto och samla credits

Vill ni ha mer credits än den delade nyckeln räcker till, skapar ni ett eget konto. Det är gratis att börja.

1. Gå till https://1min.ai och registrera dig med din egen e-postadress. Använd ett lösenord som du inte använder någon annanstans.
2. Logga in och gå till https://app.1min.ai/free-credits. Sidan samlar sätten att få gratis credits.
3. **Logga in varje dag.** Ett konto får credits för dagliga besök (kolla på sidan hur man hämtar dem).
4. **Värva varandra.** Scrolla längre ner på samma sida till **Referral**. Där finns din personliga länk. Skicka den till någon i gruppen, så får båda credits när
   personen registrerar sig (kolla på sidan exakt vad som gäller). Bjud in varandra i en ring, så får alla något.
5. Skapa en API-nyckel: öppna menyn med ditt namn, välj **API** och skapa en egen nyckel där. Lägg den i user-secrets som `ONEMINAI_API_KEY` och sätt `CHAT_PROVIDER=1minai`.
   Se `README.md`, avsnittet "Nyckeln".

Bra att tänka på:
- Bjud bara in er egen grupp och personer ni känner. Skapa **inga falska konton** för att få credits, det bryter mot tjänstens villkor.
- Använd aldrig skolans eller någon annans uppgifter. Skriv aldrig personuppgifter i det ni skickar till AI:n.
- Din personliga referral-länk och din nyckel är dina. Lägg dem aldrig i repot.
- Kontot är ert eget. Vill ni sluta använda det efter kursen går det att radera det.

**Ej kontrollerat:** att sidan `free-credits` finns och har ett avsnitt "Referral" är sant, men hur mycket credits en inbjudan ger och hur dagsbonusen hämtas
har vi inte sett själva. Skriv in vad ni hittar i er logg, så blir det rätt till nästa grupp.

### Vad ett anrop kostar

Uppmätt 2026-12-14 med en kort fråga och ett kort svar: `gpt-4o-mini` kostade ungefär **79 credits** per anrop och `gpt-4.1-mini` ungefär **182 credits**.
Det är alltså drygt dubbelt så dyrt med `gpt-4.1-mini`, så håll er till `gpt-4o-mini`. Ett anrop blir dyrare ju längre historiken är, eftersom hela
historiken skickas med varje gång. En lång chatt kostar mer per fråga än en kort. Se saldot i kontot.

### Gränser

Standard är 180 anrop per minut enligt dokumentationen, men tokens och credits är det som tar slut först. Se saldot i kontot.

## Ollama (lokalt, inga gränser)

Allt körs på er egen dator, så ingen nyckel, ingen kostnad och inga anrop som lämnar datorn. Installera från https://ollama.com och kör `ollama pull llama3.2`.
Nackdelen är att svaret går långsammare och att modellen är mindre. Det är det säkraste valet om ni är rädda för att slå i taket.

## Vilken ska vi välja?

| | Kostnad | Nyckel | Bra för |
|--|---------|--------|---------|
| `fake` | ingen | nej | Bygga och testa. Börja här. |
| Ollama | ingen | nej | Riktiga svar utan gränser. Kräver installation. |
| OpenRouter `openrouter/free` | ingen, men gränser | ja | Gruppnyckeln, lätt att komma igång. |
| 1minAI | credits, kan värvas | ja | Ett alternativ om OpenRouter är slut för dagen. |

Testerna ska ändå aldrig anropa någon av dem.

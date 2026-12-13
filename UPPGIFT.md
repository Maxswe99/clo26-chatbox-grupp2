# Inlämning 1: Tomtens automagiska chatbox

> Läs `START_HAR.md` först. Den här filen är kravlistan.

**Grupp om fyra. Projektet lämnas in av en person. Reflektionen lämnas in individuellt och privat.**
Marcus är Product Owner. Ni är teamet.

## Tidsplan

- **Delas ut:** måndag 14 dec
- **Sprint 1:** mån 14 dec till fre 18 dec. Review fre 18 dec 09-11 (handledning online).
- **Sprint 2:** mån 21 dec till sön 3 jan. Tenta ons 23 dec 09-11 (online), jul däremellan.
- **Inlämning:** söndag 3 jan 2027 23:59
- **Presentation:** måndag 4 jan 2027, första lektionen efter jul (online). Varje grupp visar upp sitt arbete. Presentationen är också er sprintreview och retrospektiv. Det är allt som sker den dagen.
- **Inlämning 2 delas ut:** måndag 4 jan, samma dag som presentationen. Deadline är fredag 15 jan. Vad den handlar om får ni veta då, men ni vet nu att den kommer.
- **Komplettering:** behöver något kompletteras får ni besked efter presentationen och en rimlig tid, så att ni kan komplettera eller vila innan nästa inlämning.

## Historien

Tomten har fått tusentals brev, och han hinner inte svara på alla. Ni ska bygga en chatbox där man kan prata med
tomten. Han ska minnas vad ni sagt tidigare i samtalet, känna till några fakta om verkstaden utan att någon frågat,
och svara som en tomte (elfiskt, vänligt, med lite jul i varje svar).

En AI gör själva svarandet. Er uppgift är **allt runt omkring**: att prata med den på rätt sätt, komma ihåg samtalet,
hantera fel, och bevisa med tester att det fungerar. Testerna ska inte köra någon AI.

## Vad ni får, och vad ni bygger

Ni får ett startrepo (se `README.md`) med en konsolapp som bygger och kör. Det innehåller **färdiga anrop** till tre
leverantörer: Ollama (lokalt, gratis), OpenRouter och 1minAI. Alla tre ligger bakom interfacet `IChatClient`, så resten av
appen vet inte vilken som används. Det är ett **Adapter**-mönster. Ni får också en `FakeChatClient` och exempel på tester.

**Ni får inte** ett färdigt projekt. Ni bygger:

| Slice | Vad | Var |
|-------|-----|-----|
| 1 | Gör tolkningen av OpenRouters svar robust (fyra former, nu klarar den bara det lyckade) | `OpenRouterResponseParser` |
| 2 | Skicka ett meddelande och få svar | **Färdig** (men utan minne) |
| 3 | Historiken: hela samtalet skickas med varje gång | `ChatSession` |
| 4 | Inbakade fakta som tomten kan från start | `ChatSession` |
| 5 | Tomteprompten (systemprompt, elfiskt) | `ChatSession` |
| 6 | Sessionen: starta nytt samtal, och (VG) spara och ladda | `ChatSession` och er egen kod |

**En slice i taget.** Skriv testet först, se det bli rött, skriv koden, se det bli grönt, committa. Klar slice, sedan nästa.

## De fyra formerna av svar från OpenRouter

Slice 1 handlar om att förstå att samma anrop kan ge fyra olika sorters svar. Filerna ligger i `tests/Chatbox.Tests/TestData/`. Er tolkning ska hantera alla, och varje fel ska bli en
`ChatException` med ett begripligt meddelande, aldrig en krasch eller en tom rad.

| # | Form | Statuskod | Hur den ser ut | Fil |
|---|------|-----------|----------------|-----|
| 1 | Lyckat svar | 200 | `choices[0].message.content` har texten, `finish_reason` är `"stop"` | `openrouter_ok.json` |
| 2 | Fel **innan** något hänt (fel nyckel, slut på kredit, för många anrop, fel modell) | Inte 200 (till exempel 401, 402, 429, 400) | `{"error": {"code": ..., "message": ...}}` och **inga** `choices` | `openrouter_error_401.json`, `openrouter_error_429.json` |
| 3 | Fel **trots** statuskod 200 | 200 | En `error` högst upp och **inga** `choices` | `openrouter_error_200.json` |
| 4 | Fel **mitt i** svaret | 200 | `choices[0].finish_reason` är `"error"`, `choices[0].error` finns, och `message.content` är bara halva texten | `openrouter_error_mid.json` |

Lägg också till två egna fall: svaret är **inte JSON** (till exempel en HTML-felsida), och svaret har **tom text**. Skriv en egen testfil för minst ett av dem.
Observera att statuskoden ensam inte räcker (form 3), och att `code` ibland är ett tal och ibland en text.

**Beslut ni måste ta och motivera i `RAPPORT.md`:** form 4 har en halv text. Ska appen visa den, eller säga att svaret avbröts? Vad är bäst för den som chattar?

## Krav (G)

Varje krav är kopplat till kursmålen (K = kunskap, F = färdighet, C = kompetens). Se även `GATES.md`.

1. **Slice 1 till 5 fungerar** med en riktig leverantör (Ollama, OpenRouter eller 1minAI), och med `FakeChatClient`. *(F: unit-tester, C: TDD)*
2. **Tester med mock.** Era tester använder en mock av `IChatClient` (NSubstitute). Inga tester anropar nätverket, kräver en nyckel
   eller kontrollerar *vad* AI:n svarar. *(K: testverktyg och ramverk, F: unit-tester)*
3. **Testdata från sparade svar.** Parsern testas mot JSON-filerna i `tests/Chatbox.Tests/TestData/`. Ni lägger till minst en egen fil. *(F)*
4. **Fel blir meddelanden.** Fel nyckel, slut på kredit, för många anrop, fel modell, och svar som slutar mitt i. Inget ger en krasch eller en
   tom rad. *(C: kvalitetssäkra)*
5. **Backlog och user stories.** En `BACKLOG.md` med minst fem user stories med acceptanskriterier i Gherkin (Given/When/Then), tidsestimat och status.
   Kanban för gruppen, med Marcus inbjuden. *(F: User Stories, Gherkin, backlog, estimera. K: Scrum)*
6. **Scrum.** Två sprintar enligt tidsplanen. Ni planerar och håller **daily scrum** (tid och sätt bestämda i förväg, och en rad i loggen varje gång), och ni håller sprintplanering,
   review och retrospektiv. Allt dokumenteras i `SCRUM.md`. **Rollerna** (Scrum Master, Testansvarig, Git-ansvarig, Dokumentationsansvarig) fördelas, och **ingen har samma roll i båda sprintarna**.
   Rollerna rapporteras i `SCRUM.md` och `GRUPP.md`. *(K: Scrum)*
7. **Ren kod och kodgranskning.** Ni kör `CODEREVIEW_PROMPT.md` innan inlämning, sparar `CODEREVIEW.md` och åtgärdar punkterna märkta **Bör** (eller motiverar). Granskningen är intern (inom gruppen). Ingen oanvänd kod: inga oanvända metoder, fält, `using` eller `NotImplementedException` kvar. Tydliga namn, kommentarer som
   förklarar *varför*. Kontrollera med byggvarningarna. *(F: Clean Code, kodkvalitetsverktyg)*
8. **Hemligheter.** API-nyckeln finns **aldrig** i koden, i repot eller i zippen. Den läses ur user-secrets eller en miljövariabel.
9. **Personuppgifter.** Samtalet sparas inte i fil eller databas utan att ni medvetet bestämt det (se slice 6). Inga personuppgifter i prompten.
   Skriv i README (avsnittet "Data och GDPR") vad som skickas till leverantören och varför det är okej.
10. **Git.** Alla i gruppen committar med sin **egen identitet** (`user.name` och `user.email`, gärna GitHubs noreply-adress), och ni skriver inte om historiken (inga force-push, ingen squash på `main`). Forken kan vara publik, så ingen hemlighet eller personuppgift hör hemma där. Alla i gruppen committar, minst tre commits var, och git-namnen stämmer med `GRUPP.md`. Ni arbetar med **egna feature-brancher** som ni skickar in med en **pull request (PR)**
    som en annan i gruppen granskar. Brancher och PR:er får **inte bli gamla**: en PR ska vara mergad inom ett dygn, och ingen feature-branch lever längre än två dagar. Inga gamla, oanvända brancher får ligga kvar, förutom de klassiska `main`, `dev` och `test`. Se `START_HAR.md`.
    Ingen pushar direkt på `main`. `bin/`, `obj/`, `.vs/` och `*.zip` ligger inte i repot.
11. **Språk i koden:** namn på engelska, utskrifter och användartext på svenska.
12. **PROBLEMLOGG.md** förs löpande: fel, glitchar och krångel, med hur de löstes och vilket test som skyddar mot att buggen kommer tillbaka. *(C: kvalitetssäkra och dokumentera)*
13. **README och RAPPORT.md** ifyllda enligt mallarna, **utan platshållare, instruktionstexter eller tomma mallrader kvar**: hur man startar, klassdiagram, beslut, testrapport, Scrum, Data och GDPR, vem som gjorde vad och AI-deklaration.

## Krav (VG)

VG bedöms bara i inlämningarna och kräver att allt i G är uppfyllt.

1. **Avancerade testscenarier.** Testa det svåra: ett fel mitt i samtalet, att historiken inte får en halv fråga utan svar, att en lång historik begränsas
   (till exempel de senaste N meddelandena), och att systemprompten alltid ligger först. *(F VG: avancerade testscenarier)*
2. **Automatisering.** Testerna körs automatiskt vid varje push (GitHub Actions) och bygget faller om ett test faller. *(F VG: automatisera testprocesser)*
3. **Analys av testresultat.** Ta fram testtäckning (`dotnet test --collect:"XPlat Code Coverage"`), tolka den och förbättra något utifrån den.
   Skriv vad ni såg och vad ni ändrade. *(F VG: analysera testresultaten)*
4. **Refaktorera och motivera.** Välj minst två ställen att refaktorera, med före/efter och varför. *(C VG: refaktorera, motivera)*
5. **Spara och ladda session (slice 6).** Om ni sparar samtal till fil: bestäm och motivera *vad* som sparas, var, hur användaren raderar det,
   och varför det är okej med personuppgifter. Testa det med en mock av filsystemet eller en temporär mapp. *(C VG)*
6. **Utvärdera.** I reflektionen: vad hade kunnat göras effektivare? Testning, Scrum, arbetssätt. *(C VG: utvärdera)*

## Så börjar ni

> **Det här betyder `<` och `>`:** allt som står mellan `<` och `>` är en **platshållare** som du byter ut mot ditt eget värde. **Tecknen `<` och `>` ska bort.**
> - `<förnamn>` blir ditt förnamn, i gemener och utan å, ä och ö. Heter du Marcus blir det `marcus`, och Åsa blir `asa`.
> - `<N>` blir ert gruppnummer, till exempel `3`.
> - Exempel: `<förnamn>-reflektion.md` blir `marcus-reflektion.md`. Det är **fel** att skriva `<marcus>-reflektion.md`.
> - Exempel: `<förnamn>-clo26-chatbox-grupp<N>.zip` blir `marcus-clo26-chatbox-grupp3.zip`.
> - Samma sak i kommandon: `dotnet user-secrets set "OPENROUTER_API_KEY" "<nyckeln>"` betyder att du skriver in din egen nyckel, utan `<` och `>`.


1. En person forkar startrepot (**Fork**, uppe till höger på GitHub) och bjuder in de andra och **`marcusjobb`** (Settings, Collaborators).
2. **Döp om forken** till `clo26-chatbox-grupp<N>` (Settings, General, Repository name). `<N>` är ert gruppnummer.
3. Alla klonar forken, inte originalet.
4. Sätt upp en kanban (Trello eller GitHub Projects) och bjud in Marcus.
5. Fyll i `GRUPP.md`.
6. Följ `README.md`: bygg, kör med `FakeChatClient`, kör testerna.
7. Lägg era user stories i `BACKLOG.md`, estimera, och börja med slice 1.

Nyckeln till OpenRouter får en person i gruppen per mejl av Marcus. Dela den aldrig i chatten eller i repot.

## Vad lämnas in, och vad allt ska heta

| Vad | Exakt namn | Var | Vem |
|-----|------------|-----|-----|
| Repot (er fork) | `clo26-chatbox-grupp<N>`, till exempel `clo26-chatbox-grupp3` | GitHub | En person döper om det |
| Zippen | `<förnamn>-clo26-chatbox-grupp<N>.zip`, till exempel `marcus-clo26-chatbox-grupp3.zip` | Classroom, en zip per grupp | En person |
| Rapporten | `RAPPORT.md` (mall: `RAPPORT.md` i startrepot) | Repots rot, ingår i zippen | Gruppen tillsammans |
| `GRUPP.md`, `BACKLOG.md`, `SCRUM.md`, `PROBLEMLOGG.md`, `README.md` | Exakt så | Repots rot, ingår i zippen | Alla ansvarar |
| Reflektionen | `<förnamn>-reflektion.md`, till exempel `marcus-reflektion.md` (mall: `REFLEKTION_MALL.md`) | Classroom, **privat**. Ligger **inte** i repot | Varje person |

**Förnamnet** är ditt eget, i gemener och utan å, ä och ö (Åsa blir `asa`). Zippen görs från branchen `main` på er fork (**Code, Download ZIP**). GitHub döper zippen `<repo-namn>-main.zip`,
så byt namn innan du lämnar in. Ligger det en zip eller en `bin`- eller `obj`-mapp i repot ska den bort, och `*.zip` står i `.gitignore`.

## Kodgranskning: intern, med en prompt

Granskningen den här gången är **intern**: ingen annan grupp granskar er. Ni granskar varandras PR:er i gruppen, och ni kör **`CODEREVIEW_PROMPT.md`**.

Prompten läser repots instruktioner, kontrollerar att ni har gjort det ni ska (filer, namn, tester, Git, Scrum, Kanban) och granskar er kod ur ett **clean code**-perspektiv. Den berättar vad ni har missat och ställer frågor,
men skriver ingen kod åt er. **Den är obligatorisk och ska köras innan ni lämnar in.** Spara svaret som `CODEREVIEW.md`, åtgärda det som är märkt **Bör**, och kör den en sista gång när allt annat är klart.
Clean code är ett kursmål. Att köra prompten räknas som AI-stöd och ska stå i AI-deklarationen.

## Presentationen (mån 4 jan)

Varje grupp presenterar i ungefär tio minuter, och **alla i gruppen säger något**. Visa:
1. **Appen:** en kort demo. Tomten minns samtalet, är en tomte, och ett fel ger ett begripligt meddelande.
2. **Testerna:** kör `dotnet test`, och visa ett test med en mock och vad det bevisar.
3. **Så jobbade ni:** er kanbantavla, en PR och er Git-historik, och rollerna i Scrum.
4. **Retrospektivet:** vad funkade, vad ändrar ni nästa gång, och hur funkade Scrum jämfört med hur ni brukar jobba?
Kan du inte vara med: skriv om det i din reflektion (avsnittet Presentationen).

## Kodgranskningen är en gate

Marcus kör **samma prompt** (`CODEREVIEW_PROMPT.md`) på er inlämning. Visar den att ni missat något som instruktionerna kräver (en gate i `GATES.md`, en fil, ett namn, ett test, oanvänd kod, en punkt märkt **Bör**),
så **får ni komplettera**. Det räknas som en gate på samma sätt som bygget och testerna: **G kräver att det är åtgärdat**. **Kör ni prompten själva, och åtgärdar det den visar innan ni lämnar in, behöver ni normalt inte komplettera något**, eftersom Marcus kör samma prompt och då inte hittar något nytt.
Det är hela poängen: prompten är till för att ni ska slippa komplettera. Kompletteringen blir bara aktuell om ni inte kört den, eller inte rättat det den pekade ut.
Den ska då vara kort: det som prompten visar, inget mer. Marcus berättar exakt vad som saknas och ni får en rimlig tid.

## Bedömning

- **Betyget sätts per person.** Koden är gemensam, men varje person visar sin egen måluppfyllelse genom reflektionen och sina bidrag i git.
- **G** kräver att alla G-krav är uppfyllda. **VG** kräver G och alla VG-krav.
- Tentan examinerar bara G-nivå.

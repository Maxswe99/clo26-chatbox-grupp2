# Börja här

Läs den här filen först och längst ner innan ni lämnar in. Den säger vad uppgiften är och exakt vad ni ska göra.

> **Det här betyder `<` och `>`:** allt som står mellan `<` och `>` är en **platshållare** som du byter ut mot ditt eget värde. **Tecknen `<` och `>` ska bort.**
> - `<förnamn>` blir ditt förnamn, i gemener och utan å, ä och ö. Heter du Marcus blir det `marcus`, och Åsa blir `asa`.
> - `<N>` blir ert gruppnummer, till exempel `3`.
> - Exempel: `<förnamn>-reflektion.md` blir `marcus-reflektion.md`. Det är **fel** att skriva `<marcus>-reflektion.md`.
> - Exempel: `<förnamn>-clo26-chatbox-grupp<N>.zip` blir `marcus-clo26-chatbox-grupp3.zip`.
> - Samma sak i kommandon: `dotnet user-secrets set "OPENROUTER_API_KEY" "<nyckeln>"` betyder att du skriver in din egen nyckel, utan `<` och `>`.

## En förvarning, så att ni kan planera

Ni har **mellandagarna** (24 dec till 3 jan) att koda på. Det är gott om tid, och meningen är att ni ska hinna göra inlämningen **riktigt bra** och lämna in den komplett **sön 3 jan**.

Mån 4 jan presenterar ni, och **samma dag delas Inlämning 2 ut** (deadline fre 15 jan, två veckor). Det är därför det lönar sig att vara klara 3 jan: då slipper ni komplettera Inlämning 1 samtidigt som ni börjar på nästa.

Så här gör ni det enkelt för er själva:
- Lägg upp en plan för mellandagarna i `SCRUM.md` (vem kodar vad, och hur ofta ni har daily).
- **Kör `CODEREVIEW_PROMPT.md` i god tid**, helst 30 dec eller 31 dec, så att ni har tid att rätta det den hittar före den 3:e.
- Vila också. Det är jul. En bra, liten, färdig inlämning är bättre än en stor som ni stressat ihop.

## Vad går uppgiften ut på?

Ni får en chatt som **redan fungerar**: du skriver, en AI svarar. Men den är dum på tre sätt:

1. **Den kommer inte ihåg något.** Säg "Jag heter Kim" och fråga sedan "Vad heter jag?", så vet den inte.
2. **Den är ingen tomte.** Den svarar som vilken AI som helst.
3. **Den går sönder när något går fel.** Fel nyckel, slut på kredit, för många anrop: då kraschar appen i stället för att säga något begripligt.

Er uppgift är att **fixa de tre sakerna**, och att **bevisa med tester att det fungerar**. Testerna ska aldrig fråga en riktig AI, för AI:n svarar olika
varje gång. Ni testar att *er kod* gör rätt, med en låtsasklient (en mock). Ni arbetar som ett Scrum-team på två sprintar, med Marcus som kund, och med Git på det sätt ett riktigt team gör.

Det är alltså **inte** en uppgift om att bygga en AI. Den är redan gjord. Det är en uppgift om att testa, och om att jobba i team.

## Så här gör ni, steg för steg

**Dag 1 (måndag 14 dec): sätt upp allt**
1. Forka repot, döp om det till `clo26-chatbox-grupp<N>`, bjud in era kamrater och **`marcusjobb`** (Settings, Collaborators). (Detaljer i `UPPGIFT.md`.)
2. Alla klonar. Kör `dotnet build` och `dotnet test`. Båda ska vara gröna.
3. Kör appen med `fake` och sedan med en riktig leverantör (`LEVERANTORER.md`). Prova "Jag heter Kim" och "Vad heter jag?" så ser ni problemet själva.
4. Fyll i `GRUPP.md`. Sätt upp er **kanbantavla** (se avsnittet Kanban nedan) och bjud in `marcusjobb` till den.
5. **Fördela rollerna** och planera **daily scrum** (tid, sätt) i `SCRUM.md`. Det görs innan ni börjar koda.
6. Skriv era user stories med Gherkin i `BACKLOG.md` (fem stycken, se mallen där). Estimera dem. Gör sprintplaneringen och börja sprint 1.

**Sprint 1 (14 till 18 dec): felen och minnet**
- **Slice 1, felen:** gör `OpenRouterResponseParser` robust. Skriv ett test per felform (filerna i `tests/Chatbox.Tests/TestData/`) och se dem bli röda. Rätta koden tills de blir gröna.
- **Slice 3, historiken:** `ChatSession` ska skicka med hela samtalet varje gång. Test först, med en mock.
- Daily scrum varje dag, med en rad i loggen i `SCRUM.md`.
- Fre 18 dec: sprintreview och retrospektiv. Skriv en rad i `BACKLOG.md` och i `SCRUM.md`. **Byt roller** inför sprint 2.

**Sprint 2 (21 dec till 3 jan): tomten och att göra klart**
- **Slice 4:** fakta som tomten kan från start (till exempel renarnas namn).
- **Slice 5:** tomteprompten, så att den pratar elfiskt.
- **Slice 6:** starta ett nytt samtal.
- Börja fylla i `RAPPORT.md`.
- Under jul (mellandagarna är er tid att koda): bestäm hur ofta ni har daily (en skriftlig tråd räknas) och skriv det i `SCRUM.md`.
- **Sön 3 jan 23:59:** inlämning. Kör `CODEREVIEW_PROMPT.md` en sista gång innan zippen.
- **Mån 4 jan:** presentation (se `UPPGIFT.md`). Ni visar appen, testerna och hur ni jobbade. Det är också er sprintreview och retrospektiv.
- Städa: ingen oanvänd kod, inget `TODO` kvar. Kör `CODEREVIEW_PROMPT.md` (obligatorisk) och gå igenom `GATES.md`.
- VG-delarna om ni vill och hinner (se `UPPGIFT.md`).
- Skriv klart `README.md` och `RAPPORT.md`. Alla skriver sin reflektion.

## Kanban: er tavla

Scrum ger rytmen (sprintar, daily), och **Kanban-tavlan** visar vad som händer just nu. Ni använder båda, och ni kan redan Kanban från Kurs 3.

- **Verktyg:** Trello eller GitHub Projects. Välj ett, och länka det i `GRUPP.md`.
- **Bjud in `marcusjobb`** till tavlan. I GitHub Projects med användarnamnet `marcusjobb`, i Trello med den e-postadress eller det namn som står i Classroom.
  **Bjud också in `marcusjobb` som medarbetare till repot** (Settings, Collaborators, Add people). Utan det kan Marcus inte se er kod.
- **Kolumner:** `Backlog` (alla stories) → `Sprint` (det ni lovat i den här sprinten) → `Pågår` → `Granskning` (PR öppen) → `Klart`.
- **Ett kort per user story eller uppgift.** Kortet har en ansvarig, ett estimat och en länk till branchen eller PR:en.
- **Högst ett kort i `Pågår` per person.** Är en uppgift klar men inte granskad: ta nästa kort först när PR:en är mergad.
- **Flytta kortet direkt** när något händer, inte i efterhand. Marcus tittar på tavlan, och den ska ha aktivitet hela perioden, inte bara på slutet.
- **Kanban-status vid inlämning** (antal kort i `Klart` och kvar i `Backlog`) skrivs i `GRUPP.md`.

## Git: så jobbar ni

Ni arbetar som på ett riktigt jobb. Reglerna är få, och de gäller alla fyra:

1. **Ingen pushar direkt på `main`.** Skydda den: på GitHub, Settings, Branches, lägg till en regel för `main` som kräver en pull request (menynamnen kan ha ändrats).
2. **En feature-branch per uppgift**, med ett namn som säger vad den gör: `feature/us-3-historik`, `feature/parser-felformer`. Skapa den från en uppdaterad `main`.
3. **Små branches.** En slice eller en del av en slice per branch, inte allt på en gång.
4. **Öppna en pull request (PR)** när testerna är gröna. Beskriv i PR:en vad den gör och vilken story den hör till.
5. **Någon annan granskar** och godkänner innan merge. Ni granskar aldrig era egna PR:er.
6. **Merga inom ett dygn.** En PR som ligger och väntar i flera dagar är ett problem: koden blir gammal och det blir konflikter. Granska varandras PR:er först av allt på morgonen.
7. **Ingen feature-branch lever längre än två dagar.** Blir en uppgift för stor: dela den. De enda brancher som får leva länge är de klassiska **`main`**, **`dev`** och **`test`**. Alla andra ska mergas och raderas.
8. **Radera branchen efter merge.** Inga gamla, oanvända brancher får ligga kvar. Git-ansvarig kollar varje vecka (`git branch -a`) att det bara är `main`, `dev` och `test` som finns kvar, plus pågående feature-brancher.
9. **Alla committar.** Det ska synas i historiken att fyra personer har skrivit kod. Små commits med meddelanden som säger vad som gjordes.
10. **Egen identitet.** Varje commit görs med din egen `git config user.name` och `user.email`. Använd gärna GitHubs noreply-adress som e-post (Settings, Emails), så syns inte din privata adress. Namnet ska stämma med `GRUPP.md`.
11. **Skriv inte om historiken.** Inga force-push och ingen squash på `main`. Merga med en vanlig merge.
12. **Er fork kan vara publik.** Lägg aldrig hemligheter eller personuppgifter i repot, inte heller i en gammal commit.

Granskningen är **intern**: ni granskar varandras PR:er inom gruppen, ingen annan grupp. Fastnar en PR på en granskare: ta det i daily scrum som ett hinder.

## Det här ska ni lämna in, och mallen finns redan

**Det finns en mall för allt.** Inget av det här är frivilligt, och ingenting saknar mall. Hittar ni något som verkar sakna mall: skapa filen ändå, med rubrikerna från `UPPGIFT.md`.
**Att något saknar mall är aldrig ett skäl att hoppa över det.** Fråga Marcus i stället.

| Vad | Mall | Namn | Var | Vem |
|-----|------|------|-----|-----|
| Repot | startrepot | `clo26-chatbox-grupp<N>` | GitHub | En person döper om |
| Gruppen | `GRUPP.md` | `GRUPP.md` | Repots rot | Alla |
| Backlog | `BACKLOG.md` | `BACKLOG.md` | Repots rot | Alla |
| **Scrum: roller, daily, sprintar** | **`SCRUM.md`** | **`SCRUM.md`** | **Repots rot** | **Alla (Scrum Master skriver)** |
| README | `README.md` (byt ut texten under "Er README") | `README.md` | Repots rot | Alla |
| **Rapport (gruppens)** | **`RAPPORT.md`** | **`RAPPORT.md`** | **Repots rot** | **Alla tillsammans** |
| Koden och testerna | `src/` och `tests/` | | Repot | Alla |
| Problemlogg | `PROBLEMLOGG.md` | `PROBLEMLOGG.md` | Repots rot | Alla, löpande |
| **Kodgranskning (clean code)** | **`CODEREVIEW_PROMPT.md`** | **`CODEREVIEW.md`** | **Repots rot** | **Alla, svaret från prompten** |
| Zippen | | `<förnamn>-clo26-chatbox-grupp<N>.zip` | Classroom | En person |
| **Reflektion (din egen)** | **`REFLEKTION_MALL.md`** | **`<förnamn>-reflektion.md`** | **Classroom, privat. Inte i repot** | **Var och en** |

**Reflektionen gör du själv, även om ni jobbat i grupp.** Kopiera `REFLEKTION_MALL.md`, döp kopian till `<förnamn>-reflektion.md` (gemener, utan å, ä och ö), svara på alla
frågor med egna ord och lämna in den privat på Classroom. Har du ingen reflektion inne har du inte lämnat in, även om koden är klar.

## Innan ni lämnar in

**Marcus kör samma prompt på er inlämning.** Kör ni den själva och rättar det den visar, behöver ni inte komplettera något: då hittar han inget nytt. Missar ni att köra den, eller rättar inte det den pekar ut, måste ni komplettera det. Det är en gate.

- [ ] `GATES.md` genomgången och ikryssad, ärligt.
- [ ] `CODEREVIEW_PROMPT.md` körd **innan** ni gjorde zippen, och svaret sparat som `CODEREVIEW.md`. Det som är märkt **Bör** är åtgärdat, resten åtgärdat eller motiverat.
- [ ] Alla filer i tabellen ovan finns och är ifyllda, inte bara rubrikerna. **Inga platshållare kvar:** inga `( ... )`, inga tomma `>`-rader, inga instruktionstexter eller `|  |`-rader från mallarna.
- [ ] Alla fyra har lämnat in sin reflektion.
- [ ] Zippen är nedladdad från er fork (**Code, Download ZIP**, på `main`) och har rätt namn och inget skräp (`bin`, `obj`, nycklar, andra zip-filer).

## Fastnar ni?

Kom till handledningen fredagar 09-11, eller skriv till Marcus. Fråga hellre för tidigt än för sent. En slice i taget, testet först.

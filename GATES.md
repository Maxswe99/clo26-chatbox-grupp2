# Gates

En gate är en kontroll som ska vara grön innan ni lämnar in. Bocka av `[x]` när ni kontrollerat, inte när ni tror.
`CODEREVIEW_PROMPT.md` går igenom samma lista och granskar dessutom koden. Kör den innan ni lämnar in.
**Marcus kör samma prompt på er inlämning. Har ni kört den och rättat det den visade behöver ni inte komplettera. Det den visar att ni missat måste annars kompletteras, och det är en gate: G kräver att det är åtgärdat.**

## Repo och struktur

- [ ] Allt som är ifyllt är **ifyllt på riktigt**: inga platshållare, instruktionstexter, tomma `>`-rader eller `|  |`-rader kvar i `README.md`, `RAPPORT.md`, `GRUPP.md`, `SCRUM.md`, `BACKLOG.md` och `PROBLEMLOGG.md`.
- [ ] `PROBLEMLOGG.md` finns och används: fel, glitchar och krångel står där med status och hur de lösts.
- [ ] Varje commit har personens **egen** `user.name` och `user.email`. Historiken är inte omskriven (inga force-push eller squash på `main`).
- [ ] Forken innehåller inga hemligheter eller personuppgifter, inte heller i gamla commits.

- [ ] Repot är en fork av startrepot, och `marcusjobb` är inbjuden.
- [ ] Repot heter `clo26-chatbox-grupp<N>` där `<N>` är ert gruppnummer utan tecknen `< >`, till exempel `clo26-chatbox-grupp3`.
- [ ] `GRUPP.md` är ifylld och stämmer med git-historiken.
- [ ] `RAPPORT.md` finns i repots rot och är ifylld (alla avsnitt, inte bara rubrikerna).
- [ ] `SCRUM.md` är ifylld: roller för båda sprintarna (ingen har samma roll två gånger), daily scrum planerad och loggad, planering, review och retrospektiv.
- [ ] `BACKLOG.md` finns med minst fem user stories med Gherkin, estimat och status.
- [ ] Kanban finns (kolumnerna `Backlog`, `Sprint`, `Pågår`, `Granskning`, `Klart`), `marcusjobb` är inbjuden till **tavlan** och den har aktivitet under hela perioden, inte bara på slutet.
- [ ] `marcusjobb` är inbjuden som medarbetare till **repot**.
- [ ] `bin/`, `obj/`, `.vs/` och `*.zip` ligger inte i repot (kontrollera även zip-filer inuti repot).
- [ ] Ingen nyckel, connectionstring eller annan hemlighet finns i repot eller i git-historiken.
- [ ] **Alla** i gruppen har committat, minst tre commits var, med meddelanden som säger vad som gjordes. Git-namnen stämmer med `GRUPP.md`.
- [ ] Arbetet har gjorts på **egna feature-brancher** (`feature/...`) som mergats via **pull requests** (`git log --merges` eller PR-listan på GitHub). Ingen har pushat direkt på `main`.
- [ ] Varje PR är granskad av någon annan än den som skrev den, och mergad **inom ett dygn**. Ingen feature-branch har levt längre än två dagar, och mergade brancher är borttagna. Det finns inga gamla, oanvända brancher kvar, förutom de klassiska `main`, `dev` och `test`.

## Bygge och körning

- [ ] `dotnet build` ger 0 fel och 0 varningar, i en färsk klon.
- [ ] `dotnet test` är grönt. Inga tester är hoppade över (`Skip`) eller bortkommenterade.
- [ ] Appen startar med `fake` och med minst en riktig leverantör.
- [ ] Fel nyckel, fel modell och ingen uppkoppling ger ett meddelande, inte en krasch.

## Test (G)

- [ ] Det finns tester av parsern för alla fyra OpenRouter-formerna, med de sparade JSON-filerna.
- [ ] Det finns tester av `ChatSession` med en mock av `IChatClient`.
- [ ] Inget test anropar nätverket, kräver en nyckel eller kontrollerar vad AI:n svarar.
- [ ] Testerna är i `Arrange / Act / Assert` och heter efter vad de bevisar.
- [ ] Historiken testas: andra frågan skickar med första frågan, första svaret och den nya frågan.
- [ ] Inbakade fakta och tomteprompten finns först i historiken, och testas.

## Kodkvalitet (G)

- [ ] `CODEREVIEW_PROMPT.md` är körd **innan inlämning** (en sista gång när allt annat var klart) och svaret ligger i `CODEREVIEW.md`, med datum. Punkterna märkta **Bör** är åtgärdade i PR:er, eller så står det varför de lämnats.
- [ ] Granskningen är intern: era PR-granskningar inom gruppen har tittat på clean code (namn, metodlängd, upprepning, död kod), inte bara om det byggs.
- [ ] **Ingen död kod.** Inga oanvända metoder, fält, egenskaper, parametrar eller `using`, inga auskommenterade block, och inga `NotImplementedException`, `TODO` eller tomma `catch` kvar. Allt som finns används.
- [ ] Varje klass har ett tydligt ansvar. `ChatSession` känner bara till `IChatClient`.
- [ ] Namn på engelska, utskrifter på svenska, kommentarer förklarar varför.
- [ ] Ingen kopierad logik.

## Scrum och dokument (G)

- [ ] Alla i gruppen är beredda att presentera mån 4 jan (app, tester, arbetssätt, retrospektiv), och kan svara på frågor om sin egen del.

- [ ] Två sprintar med en rad vardera i `BACKLOG.md` och en retrospektiv vardera i `SCRUM.md`.
- [ ] README har klassdiagram, minst tre beslut, "Data och GDPR", "Testning" och AI-deklaration.
- [ ] Zippen heter `<förnamn>-clo26-chatbox-grupp<N>.zip` med riktiga värden och utan `< >`, till exempel `marcus-clo26-chatbox-grupp3.zip`, gjord från `main`.
- [ ] Alla har lämnat in `<förnamn>-reflektion.md` privat på Classroom (inte i repot).

## Extra för VG

- [ ] Avancerade testscenarier (fel mitt i samtalet, begränsad historik, ordningen på prompten).
- [ ] Testerna körs automatiskt vid push (GitHub Actions).
- [ ] Testtäckning är mätt, tolkad och något har förbättrats utifrån den.
- [ ] Minst två refaktoreringar med före/efter och motivering.
- [ ] Om samtal sparas: vad, var, radering och GDPR-motivering står i README, och det är testat.
- [ ] Utvärderingen i reflektionen svarar på vad som hade kunnat göras effektivare.

# Scrum: roller, daily scrum och sprintar

> Den här filen är gruppens Scrum-logg. Den ligger i repots rot, heter `SCRUM.md` och följer med i zippen. Fyll i den **under** arbetet, inte i efterhand.
> Marcus är Product Owner. Resten av rollerna fördelar ni själva, och **rollerna ska bytas mellan sprint 1 och sprint 2**.

## Sprintarna

| Sprint | Datum | Sprintreview |
|--------|-------|--------------|
| 1 | mån 14 dec till fre 18 dec | Fre 18 dec 09-11, handledning online |
| 2 | mån 21 dec till sön 3 jan (tenta ons 23 dec, jul däremellan) | Mån 4 jan, som en del av presentationen, tillsammans med retrospektiven |

## Kanban-tavlan och Scrum

Sprintens stories ligger på er kanbantavla (länk i `GRUPP.md`), i kolumnerna `Backlog`, `Sprint`, `Pågår`, `Granskning` och `Klart`. Daily scrum utgår från tavlan:
vad flyttades, vad fastnar, och vilken PR väntar på en granskare?

## Roller (rapporteras här, och i `GRUPP.md`)

Varje person har **en roll per sprint**, och ingen har samma roll i båda sprintarna.

| Roll | Vad rollen gör |
|------|----------------|
| **Scrum Master** | Ser till att mötena sker och att ni följer arbetssättet. Tar bort hinder. Håller daily scrum. Skriver sprintens rader här. |
| **Testansvarig** | Ser till att varje slice har tester först, och att `dotnet test` är grönt på `main`. |
| **Git-ansvarig** | Ser till att feature-brancher, PR:er och merge följer reglerna (se `START_HAR.md`). Städar gamla brancher. |
| **Dokumentationsansvarig** | Ser till att `README.md`, `RAPPORT.md` och `BACKLOG.md` hålls aktuella. |

(Har ni tre eller fem personer: dela eller slå ihop rollerna. Alla utvecklar kod oavsett roll, och alla committar.)

| Namn     | Roll sprint 1 | Roll sprint 2 |
|----------|-----------|---------------|
| Max      | Git-ansvarig          | Dokumentationsansvarig             |
| Lazo     | Testansvarig          | Testansvarig             |
| Daniella | Dokumentationsansvarig          | Git-ansvarig             |
| Aysha    | Scrum Master          | Scrum Master             |

## Daily scrum: planeringen

Bestäm **innan** sprint 1 börjar, och skriv ner det:

- **Tid:** (samma tid varje dag, till exempel 09:15)
- **Hur:** (på campus, i en Discord eller Teams, eller skriftligt i en tråd om ni inte ses)
- **Längd:** högst 15 minuter
- **Tre frågor, var och en:** Vad gjorde jag sedan sist? Vad gör jag idag? Vad hindrar mig?
- **Under jul (24 dec till 3 jan):** ni behöver inte ses varje dag, men bestäm hur ofta, och skriv det här. En skriftlig daily i en tråd räknas.

## Daily scrum: loggen

En rad per möte, kort. Hindren är det viktigaste. Fyll i varje gång, inte i efterhand.

| Datum | Vilka var med | Hinder | Beslut |
|-------|---------------|--------|--------|
| 18 dec| Max, Daniella, Lazo, Aysha| Max hade problem med parsern för API-svar. Daniella kunde inte merga sin Pull Request på grund av behörigheter. Lazo hade problem med att spara samtalshistoriken i `ChatSession`.|  Max hade problem med parsern för API-svar. Daniella kunde inte merga sin Pull Request på grund av behörigheter. Lazo hade problem med att spara samtalshistoriken i `ChatSession`. | Max löste parserproblemen. Daniella fick rätt behörigheter och kunde merga sin PR. Lazo implementerade samtalshistoriken och fick alla 18 tester att passera. Aysha skapade Jira-projektet och lade till kort för alla fem user stories från `BACKLOG.md`.|
| 22 dec | Max, Lazo, Daniella, Aysha | Inga särskilda hinder rapporterades. | Gruppen gick igenom och uppdaterade rollfördelningen inför sprint 2 i `SCRUM.md`. |
| 23 dec | Daniella | Inga hinder rapporterades. | Daniella arbetade med Slice 4. Inbakade fakta lades först i historiken. PR #7 mergades och US-3 markerades som Klar i `BACKLOG.md`. |
| 28 dec | Max, Daniella, Lazo, Aysha | Inga särskilda hinder rapporterades. | Max gick igenom och kontrollerade sin kod för Slice 1. Daniella hade slutfört Slice 4. Aysha undersökte möjligheten att boka Sprint 1-review och retrospektiv med Marcus. Lazo deltog i diskussionen om mötet. |
| 29 dec | Max, Lazo, Daniella, Aysha | Rapporten och slutdokumentationen återstår att färdigställa. | Max rapporterade att alla fem user stories är klara och mergade till `main`, och att hela testsviten går grönt. Arbetet uppskattas vara cirka 75 % klart. Gruppen ska färdigställa dokumentationen inför inlämningen den 3 januari. Max är dokumentationsansvarig i sprint 2. |


## Sprintplanering

**Sprint 1** (mån 14 dec)
- Mål: Förbättra felhanteringen och göra det möjligt för tomten att komma ihåg tidigare meddelanden så att samtalet hänger ihop.
- Stories vi tar (se `BACKLOG.md`): US-1 och US-2.
- Estimat totalt: 7 timmar (4 + 3).


**Sprint 2** (mån 21 dec)
- Mål: Ge tomten inbyggda fakta, ett vänligt och juligt sätt att svara samt möjlighet att starta ett nytt samtal.
- Stories vi tar: US-3, US-4 och US-5.
- Estimat totalt:  6 timmar (2 + 2 + 2).

## Sprintreview och retrospektiv

| Sprint | Vad blev klart (visade vi Marcus) | Vad blev inte klart, och varför | Vad gjorde vi bra | Vad ändrar vi till nästa sprint |
|--------|-----------------------------------|---------------------------------|-------------------|---------------------------------|
| 1 | | | | |
| 2 | | | | |

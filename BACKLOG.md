# Backlog

## Stories

### US-1: Fel ger ett begripligt meddelande
Som användare vill jag få ett tydligt felmeddelande när något går fel, så att appen inte kraschar.

Estimat: 4 timmar | Status: Klar | Sprint: 1 | Ansvarig: Max

```gherkin
Scenario: Fel nyckel
  Given en leverantör som svarar 401
  When jag frågar "Hej"
  Then får jag ett felmeddelande och appen kraschar inte

Scenario: Svaret är inte JSON
  Given en leverantör som svarar med en HTML-sida
  When jag frågar "Hej"
  Then får jag ett felmeddelande
```

### US-2: Tomten minns samtalet
Som användare vill jag att tomten minns vad jag sagt, så att samtalet hänger ihop.

Estimat: 3 timmar | Status: Klar | Sprint: 1 | Ansvarig: Lazo

```gherkin
Scenario: Andra frågan
  Given att jag sagt "Jag heter Kim" och fått ett svar
  When jag frågar "Vad heter jag?"
  Then skickas första frågan, första svaret och den nya frågan med
```

### US-3: Tomten kan fakta från start
Som användare vill jag att tomten känner till verkstaden, så att han kan svara utan att jag förklarar.

Estimat: 2 timmar | Status: Klar | Sprint: 2 | Ansvarig: Daniella 

```gherkin
Scenario: Fakta finns först
  Given en ny chatt
  When jag skickar min första fråga
  Then ligger de inbakade fakta först i historiken
```

### US-4: Tomten pratar som en tomte
Som användare vill jag att tomten svarar elfiskt och vänligt, så att det känns som jul.

Estimat: 2 timmar | Status: Klar | Sprint: 2 | Ansvarig: Max

```gherkin
Scenario: Systemprompten
  Given en ny chatt
  When jag skickar en fråga
  Then ligger tomteprompten först i historiken
```

### US-5: Starta ett nytt samtal
Som användare vill jag kunna börja om, så att tomten glömmer det gamla samtalet.

Estimat: 2 timmar | Status: Klar | Sprint: 2 | Ansvarig: Max

```gherkin
Scenario: Nytt samtal
  Given ett pågående samtal
  When jag startar ett nytt samtal
  Then är historiken tom förutom systemprompt och fakta
```

| ID | Story | Estimat | Status | Sprint | Ansvarig |
|----|-------|---------|--------|--------|----------|
| US-1 | Fel ger ett begripligt meddelande | 4 h | Klar   | 1 | Max      |
| US-2 | Tomten minns samtalet | 3 h | Klar   | 1 | Lazo     |
| US-3 | Tomten kan fakta från start | 2 h | Klar   | 2 | Daniella |
| US-4 | Tomten pratar som en tomte | 2 h | Klar   | 2 | Max      |
| US-5 | Starta ett nytt samtal | 2 h | Klar   | 2 | Max      |

(Status: Att göra, Pågår, Klar.)

## Sprintar

| Sprint | Datum | Vad blev klart | Vad lärde vi oss | Estimerat mot faktiskt        |
|--------|-------|----------------|------------------|-------------------------------|
| 1 | 14-18 dec | Slice 1: parsern hanterar felsvar, ogiltig JSON och tom text; egen testfil tillagd. Slice 3: `ChatSession` sparar och skickar med samtalshistoriken. | Samma anrop kan ge fyra olika sorters svar, och statuskoden räcker inte. | 7 h estimerat; faktisk tid okänd |
| 2 | 21 dec-3 jan | Fylls i efter sprint 2 | Fylls i efter sprint 2 | Fylls i efter sprint 2        |

## Beslut och öppna frågor

-

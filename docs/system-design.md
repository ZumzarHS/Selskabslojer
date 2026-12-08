# System Design – Selskabsløjer

## 1. Teknologistak

| Område | Teknologi |
|---|---|
| Backend | ASP.NET Core Web API (.NET 11) |
| Frontend | React + TypeScript |
| UI | Material UI (MUI) |
| Realtidskommunikation | SignalR |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Versionsstyring | Git + GitHub |

## 2. Arkitektur

Applikationen bygges som en **Modular Monolith** med **Vertical Slice Architecture**.

- Platformens funktionalitet organiseres efter features.
- Spil implementeres som selvstændige moduler.
- Moduler kommunikerer gennem fælles kontrakter.
- Moduler må ikke afhænge af hinandens interne implementering.
- Backend er autoritativ for sessioner, spiltilstand og handlinger.

Der anvendes ikke microservices.

## 3. Backend

Backend organiseres i følgende områder og projekter:

```text
backend/
├── Selskabslojer.Api/
├── Platform/
│   ├── Selskabslojer.Platform.Domain/
│   ├── Selskabslojer.Platform.Application/
│   ├── Selskabslojer.Platform.Infrastructure/
│   └── Selskabslojer.Platform.Contracts/
├── Games/
│   └── XorY/
│       └── Selskabslojer.Games.XorY/
└── Tests/
    ├── Selskabslojer.Platform.Tests/
    └── Selskabslojer.Games.XorY.Tests/
```

### Ansvarsfordeling

| Projekt | Ansvar |
|---|---|
| Api | HTTP-endpoints, SignalR og applikationsopstart |
| Platform.Domain | Platformens entiteter og domæneregler |
| Platform.Application | Platformens use cases og applikationslogik |
| Platform.Infrastructure | EF Core, PostgreSQL, persistence og seeddata |
| Platform.Contracts | Offentlige kontrakter mellem platformen og spilmoduler |
| Games.XorY | X or Y-spillets konfiguration, state, regler og progression |

Platformens funktionalitet organiseres efter features, eksempelvis Games og Sessions.

Hvert spilmodul håndterer sin egen konfiguration, state, regler, handlinger og progression.

### Afhængigheder

- Api fungerer som composition root og sammensætter platformen og spilmodulerne.
- Platform.Application kan anvende Platform.Domain og Platform.Contracts.
- Platform.Infrastructure afhænger af Platform.Domain og Platform.Application.
- Spilmoduler afhænger kun af nødvendige fælles kontrakter – ikke af Platform.Domain eller Platform.Infrastructure.
- Spilmoduler må ikke referere til hinanden.

## 4. Frontend

Frontend organiseres efter funktionalitet med en opdeling mellem platformen og spilmodulerne.

- `features/`: Platformens fælles funktionalitet, herunder spiloversigt, sessioner, vært og deltagere.
- `game-modules/`: Spilmodulernes specifikke brugergrænseflader.
- `shared/`: Fælles funktionalitet, herunder SignalR-forbindelse og lokal lagring.

Hvert spilmodul kan have separate visninger til vært og spillere.

Frontend har sin egen registry, som forbinder spilidentifikatorer med de relevante React-komponenter.

## 5. Spil og sessioner

### 5.1 Game

`Game` repræsenterer en gemt spildefinition i biblioteket.

Et Game indeholder:
- Titel og beskrivelse.
- TemplateKey, som identificerer spiltypen.
- Konfiguration med spillets indhold og indstillinger.
- Synlighed og øvrige platformmetadata.

Et Game kan genbruges til flere uafhængige GameSessions.

Spillets konfiguration ændres ikke som følge af en gennemført session. En session må aldrig ændre den oprindelige spildefinition.

### 5.2 Game Template

En Game Template repræsenterer implementeringen af en bestemt spiltype.

TemplateKey identificerer spiltypen, eksempelvis `xor-y`.

Spilmodulet definerer blandt andet:
- Konfiguration og validering af spilindhold.
- Initialisering af spillets state.
- Spillets regler og progression.
- Handlinger fra host og spillere.
- Betingelser for afslutning.
- Resultater og eventuel historik.

Forskellige spil kan have vidt forskellige regler og spilforløb, men følger den samme overordnede sessionslivscyklus.

Platformen skal kunne finde den relevante template ud fra Game.TemplateKey gennem en fælles registry.

Spilmodulerne ejer deres egen spilfunktionalitet. Platformen skal ikke kende til de enkelte spils specifikke regler eller interne state-struktur.

### 5.3 Template-versionering

TemplateKey identificerer spiltypen, mens TemplateVersion identificerer versionen af spillets implementering.

Eksempel:
- `TemplateKey = "xor-y"`
- `TemplateVersion = 1`

Versionen er teknisk versionsstyring og er ikke en brugerindstilling.

GameSession gemmer den template-version, som blev anvendt ved oprettelsen. Det gør det muligt at identificere den implementering, sessionen blev oprettet til.

### 5.4 GameSession

`GameSession` repræsenterer én konkret gennemspilning af et Game.

En session indeholder:
- Reference til det oprindelige Game.
- Unik sessionskode.
- TemplateKey og TemplateVersion.
- Snapshot af spillets konfiguration (`ConfigurationSnapshot`).
- Spillets aktuelle state (`State`).
- Status og tidsstempler.
- Sessionens medlemmer.

Et Game kan have flere samtidige GameSessions.

Ved oprettelse kopieres spillets konfiguration til ConfigurationSnapshot. Senere ændringer af Game må ikke påvirke eksisterende sessions.

State ændres løbende under spillets afvikling, mens ConfigurationSnapshot forbliver uændret.

### 5.5 SessionMember

En SessionMember repræsenterer en deltager i en GameSession.

- Hver session har præcis én Host.
- Øvrige deltagere har rollen Player.
- Host er altid et sessionsmedlem.
- Host behøver ikke nødvendigvis at deltage aktivt i spillet.
- Det enkelte spilmodul afgør, hvordan en eventuel værtsdeltagelse påvirker spilforløbet.
- Gæstedeltagere identificeres gennem deres sessionstilknytning og adgangstoken, ikke alene gennem deres visningsnavn.

Gæstedeltagere har ingen selvstændig eksistens i platformen uden for deres session.

### 5.6 Sessionens livscyklus

Alle spil følger den samme overordnede livscyklus:

1. Værten vælger et konkret Game fra biblioteket.
2. Platformen opretter en GameSession med et snapshot af spillets konfiguration.
3. Der oprettes en lobby, hvor værten og øvrige deltagere kan tilslutte sig.
4. Værten starter spillet.
5. Spillet afvikles efter reglerne i den tilhørende Game Template.
6. Spillet afsluttes efter spilmodulets egne afslutningsregler.
7. Sessionen slettes eller bevares afhængigt af spiltypens behov for historik.

Platformen håndterer den fælles sessionslivscyklus, herunder oprettelse, lobby, medlemmer og sessionens overordnede status.

Spilmodulet håndterer den specifikke spilafvikling, herunder regler, handlinger, progression og afslutning.

### 5.7 Persistence og historik

Aktive sessions gemmes i databasen, så de kan håndteres ved afbrudte forbindelser og genoprettelse.

Afsluttede sessions slettes som udgangspunkt.

- Spil uden behov for historik, eksempelvis X or Y, efterlader ikke afsluttede sessions i databasen.
- Spil med scoretavler eller statistik kan bevare relevante resultater.
- Historiske resultater behøver ikke indebære, at hele sessionen og dens deltagere bevares.
- Sletning af en session skal også fjerne dens tilknyttede SessionMembers.

Der skal tages højde for, at afslutningsresultater kan nå at blive sendt til relevante deltagere, inden sessionen slettes.

## 6. Database

PostgreSQL anvendes som relationel database med Entity Framework Core.

- Generelle platformdata modelleres relationelt.
- Spiltypespecifik konfiguration og state kan gemmes som JSONB.
- Platform.Infrastructure håndterer platformens databaseadgang, migrations og seeddata.
- GameSession har en relation til Game med begrænset sletning af Game, så spildefinitioner ikke kan slettes, mens de har tilknyttede sessions.
- SessionMembers slettes sammen med deres GameSession.

## 7. Realtidskommunikation

SignalR anvendes til realtidskommunikation mellem backend og frontend.

Hver GameSession har sin egen SignalR Group, som vært og deltagere tilknyttes.

Backend validerer alle handlinger, inden sessionens eller spillets tilstand ændres. SignalR anvendes udelukkende som kommunikationslag.

Spilmodulerne bestemmer, hvilke spilrelaterede oplysninger de enkelte roller må modtage. Følsomme eller private spillerdata må ikke sendes til klienter, som ikke har adgang til dem.

## 8. Implementeringsprincipper

- Implementer kun fælles funktionalitet i Platform, når den reelt er fælles for flere spil.
- Spilspecifik logik skal forblive i det relevante spilmodul.
- Undgå at gøre Platform afhængig af konkrete spilimplementeringer.
- Brug fælles kontrakter til kommunikation mellem Platform og spilmoduler.
- Undgå unødvendig abstraktion og kompleksitet, før der er et konkret behov.
- Backend er altid autoritativ for spilregler, validering, tilladelser og state.
- Nye spil skal kunne tilføjes uden ændringer i eksisterende spils interne implementeringer.
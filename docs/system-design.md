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

Der skelnes mellem:

- **Game:** En gemt spildefinition med metadata, skabelontype og konfiguration.
- **GameSession:** En konkret gennemspilning med sessionskode, medlemmer og spiltilstand.
- **SessionMember:** Et medlem af en session med rollen Host eller Player.

Et Game kan have flere uafhængige GameSessions.

Værten er et sessionsmedlem, men spilmodulet afgør, om værten også kan deltage aktivt i spillet.

Ved oprettelse af en session gemmes et snapshot af spillets konfiguration, så ændringer i spildefinitionen ikke påvirker aktive sessioner.

## 6. Database

PostgreSQL anvendes som relationel database med Entity Framework Core.

- Generelle platformdata modelleres relationelt.
- Spiltypespecifik konfiguration og state kan gemmes som JSONB.
- Platform.Infrastructure håndterer platformens databaseadgang, migrations og seeddata.

## 7. Realtidskommunikation

SignalR anvendes til realtidskommunikation mellem backend og frontend.

Hver GameSession har sin egen SignalR Group, som vært og deltagere tilknyttes.

Backend validerer alle handlinger, inden sessionens eller spillets tilstand ændres. SignalR anvendes udelukkende som kommunikationslag.
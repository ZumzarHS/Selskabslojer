# System Design – Selskabsløjer

## 1. Teknologistak

| Område | Teknologi |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10 LTS) |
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
- Fælles funktionalitet placeres i platformen.
- Spilmoduler kommunikerer med platformen gennem fælles kontrakter.
- Spilmoduler må ikke afhænge af hinandens interne implementering.
- Backend er autoritativ for sessioner, spiltilstand og handlinger.

Der anvendes ikke microservices.

## 3. Backend

Backend opdeles i følgende projekter:

| Projekt | Ansvar |
|---|---|
| Selskabslojer.Api | HTTP-endpoints, SignalR og applikationsopstart |
| Selskabslojer.Contracts | Fælles kontrakter mellem platform og spilmoduler |
| Selskabslojer.Games.XorY | X or Y-spillets logik og regler |
| Selskabslojer.Infrastructure | Databaseadgang og persistence |

Platformens funktionalitet organiseres under `Features`, opdelt efter funktionalitet, eksempelvis Games og Sessions.

Hvert spilmodul håndterer sin egen konfiguration, state, regler, handlinger og progression.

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
- **GameSession:** En konkret gennemspilning med sessionskode, vært, deltagere og spiltilstand.

Et Game kan have flere uafhængige GameSessions.

Ved oprettelse af en session gemmes et snapshot af spillets konfiguration, så ændringer i spildefinitionen ikke påvirker aktive sessioner.

## 6. Database

PostgreSQL anvendes som relationel database med Entity Framework Core.

- Generelle platformdata modelleres relationelt.
- Spiltypespecifik konfiguration og state kan gemmes som JSONB.
- Databasekonfiguration og seeddata placeres i Infrastructure-projektet.

## 7. Realtidskommunikation

SignalR anvendes til realtidskommunikation mellem backend og frontend.

Hver GameSession har sin egen SignalR Group, som vært og deltagere tilknyttes.

Backend validerer alle handlinger, inden sessionens eller spillets tilstand ændres. SignalR anvendes udelukkende som kommunikationslag.
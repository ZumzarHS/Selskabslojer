# Udviklingsstatus

## Nuværende fase
MVP-spilindhold og platformens sessionfunktionalitet.

## Afsluttet
- GitHub-repository oprettet.
- Krav og systemdesign dokumenteret.
- Backendløsning og frontendprojekt oprettet.
- Backend opdelt i Platform og selvstændige spilmoduler.
- PostgreSQL og EF Core 11 konfigureret.
- AppDbContext og PostgreSQL-registrering konfigureret i Platform.Infrastructure.
- Indledende domænemodel implementeret for Game, GameSession og SessionMember.
- Tests tilføjet for domæneregler, sessionsforløb, medlemsforbindelser og EF Core-modellen.
- Første EF Core-migration (`InitialCreate`) oprettet og anvendt på PostgreSQL-databasen.
- Seeddata for X or Y oprettet i spilmodulet med spilfælles valgmuligheder og idempotent indlæst af Platform.Infrastructure ved API-opstart.
- Tests dækker JSON-formatet for valgmuligheder og spørgsmål samt gentagen seedning og opdatering af seed-konfigurationen.
- Indledende Copilot-instruktioner oprettet.

## I gang
- Implementering af platformens session-use cases.

## Næste skridt
1. Implementer oprettelse og deltagelse i spilsessioner.
2. Implementer spilmodulets sessionforløb for X or Y.

## Kendte problemer
- Ingen.

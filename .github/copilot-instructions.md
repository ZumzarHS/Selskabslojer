# Copilot Instructions – Selskabsløjer

## Project
Selskabsløjer is a web platform for creating, sharing and playing party games.

## Technology
- Backend: ASP.NET Core Web API (.NET 11)
- Frontend: React + TypeScript
- UI: Material UI
- Database: PostgreSQL
- ORM: Entity Framework Core 11
- Real-time communication: SignalR

## Architecture
- Modular Monolith with Vertical Slice Architecture.
- The backend consists of the API, Platform and independent Game modules.
- Platform is responsible for shared platform functionality, including games, sessions and session members.
- Each Game module owns its configuration, state, rules, actions and progression.
- Game modules must not depend on each other's internal implementation.
- Game modules must not reference Platform.Domain or Platform.Infrastructure.
- Communication between Platform and Game modules must use shared contracts.
- Platform.Domain must not depend on Application, Infrastructure or Game modules.
- Platform.Infrastructure handles database access and persistence.
- Api acts as the composition root and registers the platform and game modules.
- Backend is authoritative for game sessions, game state and player actions.
- Do not introduce microservices or a separate Common project without a concrete need.

## Development Guidelines
- Use English for code, names, comments and identifiers.
- Keep documentation in Danish.
- Prefer simple solutions over unnecessary abstractions.
- Do not introduce functionality outside the current scope without discussing it first.
- Follow the project structure and dependency rules defined in `docs/system-design.md`.
- Do not add NuGet/npm packages without a clear reason.
- Do not modify unrelated files.

## Working Method
- Inspect the existing implementation before making changes.
- Read relevant documentation in `/docs` before implementing features.
- Explain proposed architectural changes before implementing them.
- Work in small, logical steps.
- Do not overwrite existing decisions without discussing the consequences.
- Run relevant builds and tests after implementation.
- Report which files were changed and which checks were performed.
- Never create commits unless explicitly requested.

## Project Context
Use the following documents as the source of truth:
- `docs/requirements.md`
- `docs/system-design.md`
- `docs/game-templates.md`
- `docs/development-status.md`

If implementation and documentation disagree, point out the discrepancy instead of silently choosing one.
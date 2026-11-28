# ReceiptTracker contributor guide

## Repository layout

- `ReceiptTracker/` contains the ASP.NET Core Web API (`net10.0`).
- `ReceiptTracker.DbUp/` owns PostgreSQL schema migrations, which are embedded
  SQL scripts in `Scripts/`.
- `docker-compose.yaml` starts the local PostgreSQL and pgAdmin services.

## Build and validation

- Restore and build the solution with `dotnet build ReceiptTracker.slnx`.
- Run the API with `dotnet run --project ReceiptTracker`.
- Before running the API against a new local database, start Compose with
  `docker compose up -d` and apply migrations as documented in
  `ReceiptTracker.DbUp/README.md`.
- Do not put credentials in source control. Copy `.env.example` to `.env` for
  local Compose overrides; use environment variables or user secrets for the
  API connection string.

## Code conventions

- Follow `.editorconfig`; use four spaces for C# and two spaces for project and
  JSON files.
- Preserve nullable reference types and implicit usings.
- Keep namespaces, types, public members, and methods PascalCase; use camelCase
  for parameters and locals. Prefix interfaces with `I`.
- Keep controllers thin: place business logic in services and persistence access
  in repositories.
- Register new services and repositories in `ReceiptTracker/Program.cs`.
- Follow the existing API versioning convention: controller routes use
  `/api/v{version:apiVersion}` and version `1.0` unless a change requires a new
  version.

## Database changes

- Use DbUp, not EF migrations, for schema changes.
- Add a new, sequentially numbered PostgreSQL script under
  `ReceiptTracker.DbUp/Scripts/`.
- Never edit or rename a migration that may already have been applied; add a
  new migration instead.
- Keep the ASP.NET Identity EF model and the Identity SQL schema aligned when
  customizing Identity.

## Git workflow

- Use the `main` branch as the default branch.
- Keep commits focused and use Conventional Commit subjects, for example
  `feat(receipts): Add receipt search`.
- Keep commit subjects at most 50 characters, begin with a lowercase type and
  an imperative, capitalized description, and omit the trailing period.
- Issue references are optional; include only references supplied for the
  change and never invent them.
- Do not commit `.env`, user secrets, tokens, passwords, or generated build
  artifacts.

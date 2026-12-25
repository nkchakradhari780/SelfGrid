# ADR 0001 — Proposed baseline
Accepted from discussion: web only, .NET 11, Angular, PostgreSQL, Redis. Proposed: modular monolith, pgvector, hybrid agent, multi-provider, multi-user personal-first, Hangfire, SignalR, Docker. Rationale: existing expertise, complex domain and low operational overhead. Go remains viable but not selected. Revisit only with measured needs. The project is named SelfGrid. No vendor budget or deployment target selected.
## Backend database configuration

Use EF Core with Npgsql and the DefaultConnection configuration key. Existing environment variables take precedence over the optional working-directory `.env` file so deployed settings can override local defaults. The explicit `--check-db` command tests connectivity without applying migrations or starting the web server.

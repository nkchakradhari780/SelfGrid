# Implementation readiness and quality gates
No application source code generated in this documentation package. Before coding verify SDKs, Node/Angular compatibility, Docker, package versions and AI provider credentials. Pin dependencies and use lockfiles.
Testing: xUnit domain rules; Testcontainers PG/Redis integration; architecture dependency tests; Playwright registration/onboarding/plan approval/task/XP/habit/expense flows; k6 latency; mocked AI tools and injection tests.
CI: restore, lint, build, unit/integration/e2e, dependency scan, image build. Docker non-root where practical; no public DB/Redis; secrets via environment or secret store.
Observability: Serilog, OpenTelemetry, request IDs, cache hit ratio, AI latency/tokens, job failures. Hangfire persistent storage, idempotent jobs, quiet hours and timezone-aware reminders.
Definition of done: implemented UI/API, authorization, validation, migrations, cache invalidation, tests passing, documentation updated. Record actual commands and results. Deployment requires approval.

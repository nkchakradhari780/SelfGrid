# High-level design
Angular SPA → Nginx HTTPS → ASP.NET Core .NET 10 modular monolith → PostgreSQL/pgvector and Redis. Hangfire persistent jobs, SignalR authenticated updates, provider-independent AI adapter. Docker Compose locally; optional Prometheus/Grafana.
```mermaid
flowchart TD
 Browser --> Nginx --> API
 API --> Modules
 Modules --> PG[(PostgreSQL)]
 Modules --> Redis[(Redis)]
 API --> Agent
 Agent --> Modules
 Agent --> LLM[AI providers]
 Worker --> Modules
```
Modules own schemas; cross-module writes via contracts/events. Transactional outbox for durable events; consumers deduplicate. Start single instance; scale API and workers independently when measured demand warrants. No Kafka/Kubernetes initially.

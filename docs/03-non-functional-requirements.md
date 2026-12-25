# Non-functional requirements
- Initial p95 targets: cached reads 150 ms, CRUD 500 ms, dashboard 800 ms, excluding AI; benchmark with 20 concurrent users and representative seeded data; revise after measurement.
- WCAG 2.2 AA target, keyboard navigation, responsive layout, reduced motion.
- HTTPS, least privilege, user isolation, sanitized Markdown, secure uploads, secret redaction.
- Manual features survive AI outage; noncritical cache falls back to database; security failures fail closed.
- Initial recovery objectives: RPO 24h, RTO 4h, subject to hosting budget; test restores.
- Structured logs, traces, metrics, health/readiness, dependency scans.
- UTC instants and IANA timezone for recurrence; decimal monetary values.
- No claimed performance or security verification before tests.

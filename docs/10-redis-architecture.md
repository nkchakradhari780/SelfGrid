# Redis architecture
Cache-aside; read cache then DB, populate with TTL jitter. After DB commit invalidate affected keys; durable outbox retries invalidation; versioned keys where stale repopulation matters. Single-flight protection for hot keys.

| Key suffix (prefix selfgrid:env:) | TTL |
|---|---|
| cache:user:{id}:profile | 30m |
| cache:user:{id}:dashboard | 5m |
| cache:user:{id}:tasks:{date} | 5m |
| cache:user:{id}:analytics:{range} | 15m |
| cache:user:{id}:finance:{month} | 5m |
| auth:session:{id} | bounded by session |
| auth:otp:{challenge} | 5m |
| auth:reset:{hash} | 15m |
| auth:attempts:{hash} | 15m configurable |
| auth:revoked:{jti} | remaining token life |
| ai:context:{owner}:{conversation} | 60m |

Use StackExchange.Redis shared multiplexer, atomic counters, no raw tokens/passwords. Separate security state from evictable cache in production. Durable sessions/revocations in PG; cache outage must not authorize revoked users. Monitor latency, evictions, hit ratio and failures. SignalR backplane only when scaling requires it.


## V4 contribution graph update

Contribution cache versioning and invalidation: see 23-contribution-graphs/02-data-and-api.md.

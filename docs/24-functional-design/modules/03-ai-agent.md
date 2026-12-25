# 03 — AI personal agent

Requirement anchor: FR-03 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Conversational planning and actionable, permissioned assistance backed by real application data, not a chatbot that merely writes advice.

## Data ownership
Conversation, Message, Summary, Memory, AgentRun, ToolExecution, ActionProposal, Approval, AIUsage; application modules own all mutations.

## Domain rules
Hybrid autonomy; explicit user intent for simple low-risk writes; significant or destructive changes require proposal approval bound to exact payload/version. Treat tool results/attachments as untrusted; no unrestricted SQL, external transactions or silent cross-provider disclosure.

## Integration
Read authoritative tools for all 20 modules subject to consent; update via module commands, outbox and user-scoped real-time invalidation.

## Page specifications

### FDS-03.01 — Assistant conversations

**Suggested route:** `/ai` (adapt to existing route if equivalent).

**Layout and widgets:** Desktop conversation sidebar with search/new/archive; central readable chat, input, file upload if supported, send/stop, model selector, cards for tool actions and plan previews. Mobile collapses sidebar.

**On load / read contract:** GET conversations(cursor,search,status) → id,title,updated,preview; GET messages(id,cursor) → role,content,created,runState,structuredCards,attachment refs. Model capabilities/limits from backend.

**User actions → command and result:**
- NewConversation {title?} → id.
- SendMessage {conversationId,content,attachmentIds,modelId,clientMessageId} → persisted user msg + runId; stream chunks/tool states; final persisted answer.
- StopRun {runId} → cancel future processing; display completed tools accurately.
- Rename/archive/delete selected conversation via appropriate command; refresh list.

**Validation and side effects:** Only owner and consented context. Sanitize Markdown/code. Never store partial stream as verified completed action. Disable overlapping runs per conversation or explicitly queue. Delete conversation obeys memory retention policy.

**Page states:** Empty starter prompts relevant to user; provider down manual features remain; reconnect with run status; rate limit with retry time; partial stream marked.

**Acceptance test:** Ask to plan week, see actual tool retrieval and proposal; refresh during run, final history persists; cross-user conversation access denied.



### FDS-03.02 — Proposals and approvals

**Suggested route:** `/ai/actions` (adapt to existing route if equivalent).

**Layout and widgets:** Inbox with pending/approved/rejected/expired/failed, risk badge, source conversation, before/after schedule/tasks/budget diff, affected links, approve/reject/adjust.

**On load / read contract:** GET action proposals → id, tool, risk, typed input summary, baseVersion, expiry, status, diff, conflicts.

**User actions → command and result:**
- Approve {proposalId,expectedVersion,idempotencyKey} → validate exact proposal, execute owning service, execution receipt.
- Reject {id,reason?} → rejected, no mutation.
- Adjust → generate new proposal; supersede original.

**Validation and side effects:** Do not approve expired or stale state. Approval is single-use, server verifies hash/version/owner and tool policy. Bulk effects disclose scope. Never auto-execute finance transactions.

**Page states:** No pending approvals; conflict shows changed relevant state; partial failure reports each action, retry safely only failed action.

**Acceptance test:** User approves routine reschedule once; repeated approval creates no duplicates; stale proposal rejects rather than overwriting.



### FDS-03.03 — Memory and personalization

**Suggested route:** `/ai/memory` (adapt to existing route if equivalent).

**Layout and widgets:** Search/filter by category/source, consent banner, memory card with value, provenance, timestamp, edit/delete, retrieve toggle; separate persistent vs conversation context.

**On load / read contract:** GET memories(cursor,category,search) → id, summary, source reference, importance, consent, lastUsedAt, version; no vector payload.

**User actions → command and result:**
- Add/EditMemory {category,text,sourceRef?,version} → validated record; enqueue embedding.
- DeleteMemory {id,version} → remove from retrieval and related indexes/cache.
- Disable retrieval category → confirm and update policy.

**Validation and side effects:** Sensitive memory opt-in, owner filtered embeddings, no inference saved without clear permission for sensitive facts; deletion cannot be undone by stale Redis context.

**Page states:** Embedding pending/error allows lexical search; empty list; source no longer available label.

**Acceptance test:** Delete stored preference; later agent does not retrieve it, even if past thread summary still contains superseded data.



### FDS-03.04 — Provider, usage and agent settings

**Suggested route:** `/ai/settings` (adapt to existing route if equivalent).

**Layout and widgets:** Provider/model selector with capabilities, usage counters and configurable limit; autonomy controls by action type, privacy/fallback settings, connection status.

**On load / read contract:** GET model registry, effective permissions, usage period/token counts, estimated costs where provider pricing configured, connection health (no secret).

**User actions → command and result:**
- SelectModel {providerId,modelId} → preference saved.
- SetAutonomy {allowedLowRiskTools,approvalRules} → restrict permissions.
- SetUsageLimit {amount,unit,period} → config checked against system cap.
- Test configured provider → status; administrator configures secret outside UI.

**Validation and side effects:** No unsupported model claimed; cost estimate labeled; enforce server side limits including concurrency; explicit fallback consent. No API keys in client.

**Page states:** Unconfigured provider CTA; limit reached; health degraded; settings saved.

**Acceptance test:** Disable low-risk task creation, then agent must propose; usage caps stop provider calls without breaking manual workflows.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.

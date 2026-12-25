# 01 — Identity and authentication

Requirement anchor: FR-01 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Secure entry, account recovery and control of devices. Authentication screens are not productivity dashboards.

## Data ownership
Identity owns User, Role, EmailChallenge, PasswordResetChallenge, Session, RefreshTokenFamily and SecurityAudit; profile data remains in Profiles.

## Domain rules
Use existing short-lived JWT + rotating HttpOnly refresh cookie, PostgreSQL authoritative session state & Redis security accelerators. Verify CSRF on cookie operations; no raw secrets in API responses, URLs or logs. Rate-limit sensitive endpoints and prevent account enumeration.

## Integration
On first verified login route to onboarding; on expired/invalid session clear user-specific query state, disconnect SignalR and redirect to login. Only safe same-origin return URLs.

## Page specifications

### FDS-01.01 — Sign in

**Suggested route:** `/auth/login` (adapt to existing route if equivalent).

**Layout and widgets:** Centered compact card, email/password, show password, remember me, sign-in, recovery/register links; no sidebar.

**On load / read contract:** GET auth capabilities only if supported; unauthenticated. Existing auth check may redirect authenticated users.

**User actions → command and result:**
- Submit Login {email,password,rememberMe} → access token, session metadata, profile completion flag; secure refresh cookie; initialize authenticated state and route to requested authorized page or Today.
- Forgot password → recovery page.

**Validation and side effects:** Validate email shape, required fields server-side; generic invalid credentials response, 429 cooldown. Unverified users receive verification path without exposing account existence to arbitrary callers.

**Page states:** Submitting disables duplicate request; invalid credentials inline; network retry; no token in persistent browser storage.

**Acceptance test:** Valid verified credentials reach Today/onboarding; invalid credentials never authenticate; logout elsewhere invalidates session.



### FDS-01.02 — Register and verify email

**Suggested route:** `/auth/register` (adapt to existing route if equivalent).

**Layout and widgets:** Two-step registration then verification notice; name/email/password/confirm; password requirements; resend cooldown.

**On load / read contract:** Public registration config; no user enumeration. Verification token/code accepted from approved flow, never display it.

**User actions → command and result:**
- Register {name,email,password} → generic pending response; send verification challenge.
- Verify {challengeId,codeOrToken} → verified result; sign in.
- Resend {email} → neutral acknowledgement.

**Validation and side effects:** Unique normalized email, password policy, expired/used challenges rejected; avoid duplicate users; never reward registration XP.

**Page states:** Pending verification, expired link, cooldown, unavailable email provider with neutral recovery instructions.

**Acceptance test:** Create account, verify once, repeat verification cannot create second account; unverified credentials rejected.



### FDS-01.03 — Password recovery and reset

**Suggested route:** `/auth/forgot-password` (adapt to existing route if equivalent).

**Layout and widgets:** Email request form; reset screen with new/confirm password and link expiry message.

**On load / read contract:** No private profile or account details; challenge validation returns eligibility only.

**User actions → command and result:**
- RequestReset {email} → generic success.
- ResetPassword {challenge,newPassword} → password updated and revoke existing sessions; redirect to login.

**Validation and side effects:** Never log token; single use, TTL; validate confirmation locally and password on server.

**Page states:** Expired/used challenge offers restart; network error preserves form excluding secrets.

**Acceptance test:** Reset expires/revokes prior sessions; reused token fails, enumeration not possible.



### FDS-01.04 — Security and devices

**Suggested route:** `/settings/security` (adapt to existing route if equivalent).

**Layout and widgets:** Password change form, session list (current marker, device label, created/last activity, approximate IP only if collected), revoke actions, login history.

**On load / read contract:** GET sessions and own limited security history; only current user, paginated.

**User actions → command and result:**
- ChangePassword {currentPassword,newPassword} → rotate/revoke sessions per policy.
- RevokeSession {sessionId} → session revoked; list updates.
- LogoutAll → confirm; revoke all including current, redirect.

**Validation and side effects:** Step-up/re-auth for sensitive actions; cannot revoke other user sessions. Immediate revocation must use authoritative session checks even when Redis down.

**Page states:** No other devices; stale session list refresh; auth unavailable fail closed.

**Acceptance test:** Revoke second browser, its next protected request fails; no private auth material rendered.



### FDS-01.05 — Account privacy, export and deletion

**Suggested route:** `/settings/account` (adapt to existing route if equivalent).

**Layout and widgets:** Account details, download request, retention explanation, delete account danger zone with confirmation.

**On load / read contract:** Account status, export job status, deletion eligibility and retention policy.

**User actions → command and result:**
- RequestExport {format} → jobId; status/download after ready.
- RequestDeletion {confirm,reAuth} → deletion workflow, disable sessions; show pending or terminal result.

**Validation and side effects:** Owner only, short-lived authorized exports; delete/filter all module records, memories, projections/caches following retention policy; no false promise immediate purge of backups.

**Page states:** Export queued/failed/ready/expired; deletion pending; cancellation only if supported.

**Acceptance test:** Export includes authorized module records; deletion invalidates access and removes data according to documented retention.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.

# 02 — Profile, onboarding and preferences

Requirement anchor: FR-02 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Capture real constraints so every plan is realistic, personal and changeable.

## Data ownership
Profile, LifeArea, Preference, AvailabilityRule, FixedCommitment, TargetVersion; Identity owns credentials.

## Domain rules
Use IANA timezone and date-effective schedules/targets. Current values must not rewrite historical logs. Private/optional fields skippable.

## Integration
Planning reads availability, Calendar shows commitments, Analytics groups by life area and uses target versions, AI retrieves consented preferences.

## Page specifications

### FDS-02.01 — First-run onboarding

**Suggested route:** `/onboarding` (adapt to existing route if equivalent).

**Layout and widgets:** Progress wizard: basics → work/life schedule → goals/areas → learning/fitness availability → review; optional conversational assistant. Show weekly time budget.

**On load / read contract:** GetProfileDraft → name, locale, zone, currency, onboardingStep, existing choices; preset areas/skills templates (editable).

**User actions → command and result:**
- SaveStep {step,fields,version} → durable draft.
- Add fixed commitment {weekdays,startLocal,endLocal,zone,type} → availability preview.
- CompleteOnboarding {version,selectedAreas,goalSeeds} → active profile and reviewable initial plan proposal; go Today.

**Validation and side effects:** No automatic 3 hours if capacity insufficient; protect rest, commute and cooking. Warn overlaps, allow overnight block; optional fields skip. Draft is resumable.

**Page states:** Resume interrupted wizard; skip optional details; conflict preview and revise; AI unavailable manual wizard works.

**Acceptance test:** Supply 10–19 work, commute and 180 min learning aspiration; proposals fit actual remaining time; no fake completion.



### FDS-02.02 — Profile

**Suggested route:** `/settings/profile` (adapt to existing route if equivalent).

**Layout and widgets:** Avatar/name, occupation, timezone, language, currency, work mode, preferences, editable sections with save/cancel.

**On load / read contract:** GET /users/me → profile fields, effective settings, version; avatar URL.

**User actions → command and result:**
- UpdateProfile {changedFields,version} → updated profile; invalidate context and profile.
- Upload avatar → validated attachment reference.
- Change zone → preview effect on future planning; confirm effective date.

**Validation and side effects:** Currency preference changes display/default new records, not historical transaction currency. Zone changes prospective; validate file size/type.

**Page states:** Unsaved changes guard; error field messages; saved confirmation.

**Acceptance test:** Changing currency does not relabel historical amounts; profile persists across refresh.



### FDS-02.03 — Availability and routines

**Suggested route:** `/settings/availability` (adapt to existing route if equivalent).

**Layout and widgets:** Weekly grid with fixed work/commute, sleep, meals, chores, flexible learning and fitness; capacity meters per day; exceptions date picker.

**On load / read contract:** Availability rules, effective dates, exceptions, active plan conflicts.

**User actions → command and result:**
- Create/EditRule {title,days,start,end,type,validFrom} → preview overlaps/remaining minutes.
- AddException {date,availabilityOverride,reason} → capacity update.
- SaveChanges {expectedVersion} → propose reschedule if needed.

**Validation and side effects:** Preserve existing completed schedule. Overlapping commitments shown, no double subtraction of minutes. No replan without requested approval.

**Page states:** Conflict overlay; zero free time suggests rescope; no schedule empty prompt.

**Acceptance test:** Add office commute and see AI/planner availability change while historical schedule remains.



### FDS-02.04 — Life areas and targets

**Suggested route:** `/settings/life-areas` (adapt to existing route if equivalent).

**Layout and widgets:** Editable ordered life area cards with color/icon, optional target chips; add custom, archive, reorder. Target history drawer.

**On load / read contract:** GET life areas including active/archived; target versions fields metric, unit, period, direction, target value, start date.

**User actions → command and result:**
- CreateArea {name,color,icon} → area id.
- SetTarget {areaId,metric,unit,period,value,effectiveFrom} → new target version.
- ArchiveArea → preview linked goals/tasks; archive without destructive cascade.

**Validation and side effects:** No duplicate active names owner-scoped; older reports retain old target and labels. Positive target or explicit binary rule; no unsafe defaults.

**Page states:** No areas: offer presets; conflict/version reload; cannot remove system identity data.

**Acceptance test:** Add custom area, log activity, set new target next week; old reports unchanged.



### FDS-02.05 — App and AI preferences

**Suggested route:** `/settings/preferences` (adapt to existing route if equivalent).

**Layout and widgets:** Tabs: appearance, default week start, locale, date format, privacy/AI memory, reminder shortcuts.

**On load / read contract:** Preference values, consent flags, allowed provider modes and feature flags.

**User actions → command and result:**
- SavePreferences {theme,weekStart,dateFormat,consents,...} → version; UI and reports react.
- Open AI memory management; open notification settings.

**Validation and side effects:** Do not collect secret keys in browser. Consent revocation stops future retrieval and triggers appropriate cleanup; theme purely presentation.

**Page states:** Loading skeleton; feature unsupported explanation; unsaved state.

**Acceptance test:** Switch dark/light and week start; calendar uses config; opt-out from journal context prevents retrieval.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.

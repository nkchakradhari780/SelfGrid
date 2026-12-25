# 18 — Calendar and scheduling

Requirement anchor: FR-18 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
One schedule for all commitments, events and deadline visibility, not a second independent planner.

## Data ownership
CalendarEvent for independent event, recurrence and source links; Plan owns ScheduleBlock, Task owns task deadline, Habit owns occurrence; projections merged at read.

## Domain rules
Source-owned command modifies linked items. Local dates and timezone explicit, all-day handling, DST, recurrence exceptions; conflicts warn and prevent where hard blocks.

## Integration
Planner and Today share schedule, reminders read same dates; focus actual time optional overlay separate from plan.

## Page specifications

### FDS-18.01 — Calendar day/week/month/agenda

**Suggested route:** `/calendar` (adapt to existing route if equivalent).

**Layout and widgets:** Date navigation, Today button, view switch, filters source/area, month dots/chips, week/day time grid, all-day row, agenda and conflict icon.

**On load / read contract:** GET calendar(from,to,zone,types) → id,sourceType,sourceId,title,start,end,allDay,zone,color,status,version,conflicts.

**User actions → command and result:**
- Select date/view/filter; click event → detail drawer.
- Drag/drop linked block → source reschedule command with conflict preview.
- Click empty slot → new event form; export iCalendar.

**Validation and side effects:** One linked item appears once; deadlines all-day distinct from time block; plan event not counted as done. Do not claim external sync.

**Page states:** No events; overlap warning; invalid drag reverts; data partial.

**Acceptance test:** Move scheduled task in calendar and see planner/Today same time; status unchanged.



### FDS-18.02 — Event editor and details

**Suggested route:** `/calendar/events/:eventId` (adapt to existing route if equivalent).

**Layout and widgets:** Title, event type, date/start/end/all-day/zone, area, recurrence, reminders, linked source; detail and edit/deletion scope.

**On load / read contract:** GET event or source detail, recurrence, attendees not in scope unless implemented; active reminders.

**User actions → command and result:**
- CreateEvent {title,start,end,zone,allDay,recurrence?,areaId,reminder?} → independent record.
- Edit linked task/habit/block → delegate to owning feature.
- Delete independent event {scope,version}, linked source cancel per rule.

**Validation and side effects:** End > start, recurrence expansion bounded, DST ambiguity handled; no deleting actual logs from calendar deletion; event source owner validated.

**Page states:** Conflict preview with alternative time; no source found; update version conflict.

**Acceptance test:** Create one event, edit just next occurrence, prior recurrence unchanged.



### FDS-18.03 — Schedule conflicts and export

**Suggested route:** `/calendar/conflicts` (adapt to existing route if equivalent).

**Layout and widgets:** List conflicting commitments, time ranges, hard/soft labels, alternative slots, date range export selection.

**On load / read contract:** GET conflicts(range) from planning/calendar/availability; events eligible for export.

**User actions → command and result:**
- ResolveConflict {blockId,newStart,newEnd,version} → preview and apply via source.
- GenerateICalendar {range,filters} → authorized export.

**Validation and side effects:** No automatic moving hard work/sleep blocks without permission; exports not live integration; private details opt-in.

**Page states:** No conflicts positive state; none feasible suggest manual priority adjustment; export failure.

**Acceptance test:** Overbook study and commute; choose alternative slot; conflict cleared, original audit remains.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.

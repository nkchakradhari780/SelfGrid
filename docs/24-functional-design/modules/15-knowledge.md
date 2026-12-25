# 15 — Reading and knowledge management

Requirement anchor: FR-15 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Build durable reading, notes and personal knowledge searchable by user and authorized AI.

## Data ownership
Book, ReadingSession, BookProgress, Note, Tag, Resource, NoteLink, AttachmentRef, EmbeddingJob; Knowledge owns actual pages/notes.

## Domain rules
Private default; page bounds validate; separate pages newly covered vs reread; notes sanitized; embeddings owner-scoped and deletable.

## Integration
Habits links reading session; Learning/Projects link notes and resources; AI retrieves authorized context; Analytics uses reading minutes/pages and contribution events.

## Page specifications

### FDS-15.01 — Reading library

**Suggested route:** `/reading` (adapt to existing route if equivalent).

**Layout and widgets:** Books grid/list tabs To read/Reading/Completed/Paused; cover optional, current page/total, last session, add book and reading target; recent reading.

**On load / read contract:** GET books(cursor,status,search) → id,title,author,totalPages,currentPage,progress,status,lastReadAt; targets and period pages.

**User actions → command and result:**
- AddBook {title,author,totalPages?,coverRef?,status} → book.
- StartReading {id} → session form/timer.
- Change collection status → versioned update.

**Validation and side effects:** Total pages optional, no percent if unknown; cover from user or allowed source; completion confirmation not automatically by time.

**Page states:** No books; unknown total pages; paused history.

**Acceptance test:** Add book, log first session, progress and reading target update without manually editing two records.



### FDS-15.02 — Book detail and reading log

**Suggested route:** `/reading/:bookId` (adapt to existing route if equivalent).

**Layout and widgets:** Book info/progress bar, log form date/start/end page/duration, notes/key takeaways, session history, mark complete, goal links.

**On load / read contract:** GET book detail and sessions(cursor), page coverage, reading goal and notes links.

**User actions → command and result:**
- LogReading {bookId,startPage,endPage,minutes,date,notes,focusRef?,habitOccurrenceId?,clientId} → session and page coverage.
- Correct session/version; MarkBookComplete {date,evidence?} → status.
- Add takeaway → Note.

**Validation and side effects:** Define pages as inclusive range or explicit pages read consistently; reject outside known bounds, distinguish reread coverage; no duplicate time/XP with habit/focus.

**Page states:** Rereading label, no page total, overlap prompt, correction conflict.

**Acceptance test:** Read pages 1–10 and reread 5–10; total reading pages/activity and unique coverage separately correct.



### FDS-15.03 — Knowledge workspace

**Suggested route:** `/knowledge` (adapt to existing route if equivalent).

**Layout and widgets:** Search input and sidebar tags/categories/favorites; note cards, resource list, recent, filters; create note/link/upload where supported.

**On load / read contract:** GET notes/resources(cursor,query,tags,kind) → safe snippet,title,updatedAt,tags,linked entity refs; authorized search only.

**User actions → command and result:**
- CreateNote {title,bodyMarkdown,tags,links} → note.
- SaveResource {title,url,type,tags} → resource.
- Favorite/archive selected item.
- Search semantic toggle → owner-filtered results with source links.

**Validation and side effects:** Sanitize Markdown and links; no arbitrary crawling; private notes never searchable by another user. Embedding optional fallback lexical.

**Page states:** No notes; search no matches; indexing pending; unsupported file type.

**Acceptance test:** Save note linked to Linear Regression topic; search and open from topic without copy.



### FDS-15.04 — Note editor and linked resources

**Suggested route:** `/knowledge/notes/:noteId` (adapt to existing route if equivalent).

**Layout and widgets:** Title, Markdown editor/preview, tags, backlink panel (skill/project/book/goal), attachments and edit history; save/cancel.

**On load / read contract:** GET note(id) body, version, links, authorized attachments, embedding index status.

**User actions → command and result:**
- UpdateNote {title,body,tags,linkIds,version} → save; trigger index.
- AttachFile {attachmentId} → validated association.
- Link/Unlink topic/project/book.
- Delete/archive → remove searchable projection per policy.

**Validation and side effects:** Prevent unsafe script/HTML; no unrestricted private file URLs; stale edit conflict, deleting note must remove stale memory references when applicable.

**Page states:** Dirty guard, upload failed, indexing failure lexical fallback.

**Acceptance test:** Edit note, update search result; delete no stale semantic retrieval.



### FDS-15.05 — Reading analytics

**Suggested route:** `/reading/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Daily/weekly/monthly/yearly pages, reading minutes, books completed, adherence, heatmap, book breakdown and review.

**On load / read contract:** GET reading metrics(range) → unique coverage/pages read distinction, completed books, actual minutes, targets, coverage.

**User actions → command and result:**
- Click date/chart → session history, filter book; export; generate reading review.

**Validation and side effects:** No target denominator if unknown; repeat page coverage not added as new pages; completed status evidence date.

**Page states:** No history or goal, period partial, unknown book total.

**Acceptance test:** Reconcile pages/minutes with session ranges; reading habit logs do not duplicate contribution.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.

# Knowledge
Requirement: FR-15

## Functional scope
- Books
- pages
- reading sessions
- notes
- tags
- resources
- attachments
- semantic search

## Domain records
Book, ReadingSession, Note, Tag.

## Business rules
Private by default; page bounds validated; sanitize Markdown.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Log pages and retrieve related authorized notes. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Reading and knowledge requirements](../21-integrated-development/08-reading.md), mandatory for this module.

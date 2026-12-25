# SelfGrid / LifeOS — Functional Design Specification (FDS)
**Revision:** 1.0, extension to LifeOS Pre-Development Docs V4  
**Scope:** Web existing application; 20 modules, 96 logical screen surfaces.  
**Status:** Proposed target design, not assessment of repository or completed implementation.

## Purpose
The existing V4 requirements covered functional modules but left screen-level behavior implicit. This package makes the product contract explicit. It is an additive overlay: copy the entire docs/24-functional-design folder into the existing repository. Do not replace existing source, existing docs, AGENTS.md or migrations. LifeOS was the V4 placeholder name; use the application's existing brand (e.g. SelfGrid), routes, API names and actual component conventions.

## Precedence and usage
1. Existing explicit user decisions and V4 functional requirements (FR-01–20, INT-01–15, PP-01–08, CG-01–10).
2. FDS clarifies detailed workflows and proposed implementation contracts. If a design extension conflicts with an existing approved decision, document the conflict and choose the compatible variant; escalate only material ambiguity.
3. Existing repository determines actual routes, entity/property names, project structure and dependency versions. The suggested routes, fields and command names in these documents are not claims of current implementation or mandatory renames.
4. Before changing each module, map its current pages, endpoints, domain services, data ownership, and tests to these requirements. Classify each surface: missing, static, partly functional, correctly implemented, or verified.
5. Keep working behavior. Fix missing end-to-end functionality first, then layout. Avoid a rewrite, new duplicate APIs or redundant navigation tabs. Screens may be existing route, tab, dialog or drawer.

## Reading order
- [Shared experience and UI layout](01-shared-experience.md)
- [Data contracts, error states and event integration](02-data-and-interactions.md)
- [Metrics and cross-module examples](03-metrics-and-workflows.md)
- [AI action permissions and UI](04-ai-action-contract.md)
- [Existing-app integration and test plan](05-implementation-audit.md)
- [Page inventory](page-inventory.md) ([CSV](page-inventory.csv))
- 20 module documents in modules/, numbered to match V4.

## Goal of every page
Each page must answer a user question or enable a concrete action. A functional page fetches actual owner-authorized data, handles loading/empty/error, validates input, calls the correct business command, shows actual result, refreshes dependent views, and supports verification. No static demo records masquerading as user data. No dead buttons. No application-wide redesign until the current navigation, existing UI system and actual APIs have been inspected.

## Scope
Retain Angular, ASP.NET Core .NET 10, PostgreSQL/pgvector, Redis, modular architecture, owner isolation, and web-only scope. Native mobile/desktop and wallpaper remain deferred. Actual source, running app, route list and backend OpenAPI were not provided; these specifications are intentionally repository-independent. Feature-level data contracts are detailed design targets, not a complete executable OpenAPI or migration set. 

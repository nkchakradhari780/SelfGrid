# AI Agent
Requirement: FR-03

## Functional scope
- Chat history
- streaming
- search
- archive
- attachments
- model selection
- structured plans
- tool calls
- approvals
- memory
- usage limits

## Domain records
Conversation, Message, Memory, AgentRun, Proposal, ToolExecution.

## Business rules
Hybrid autonomy; no unrestricted SQL or financial execution; validate all tool arguments.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Generate a plan, approve it once, verify persisted tasks. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

# Finance
Requirement: FR-11

## Functional scope
- Accounts
- income
- expenses
- transfers
- budgets
- bills
- recurring transactions
- savings
- SIP/FD/investment records
- net worth

## Domain records
Account, Transaction, Transfer, Budget, SavingsGoal, Valuation.

## Business rules
Decimal money; transfers excluded from income/expense; no real payments or trades.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Transfer between accounts; verify unchanged net worth and spending. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Money management requirements](../21-integrated-development/04-finance.md), mandatory for this module.

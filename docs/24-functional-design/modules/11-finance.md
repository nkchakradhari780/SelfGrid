# 11 — Money management

Requirement anchor: FR-11 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Manual personal finance system for salary, daily expenses, budgets, savings, investments and planned living costs. No bank access or actual trades.

## Data ownership
FinancialAccount, Category, Transaction, Transfer, Budget, BudgetLine, Bill, RecurringRule, SavingsGoal, ContributionLink, InvestmentRecord, Valuation.

## Domain rules
Decimal money, ISO currency; aggregate separately unless explicit FX quote/version. Transfers are two linked balance movements excluded from income/expense; never double-count savings or project transactions. Corrections audit changes.

## Integration
Project costs reference finance records; daily timeline safe labels; AI reads with authorization and proposes budget/plans, not transactions without explicit user logging intent.

## Page specifications

### FDS-11.01 — Finance overview

**Suggested route:** `/finance` (adapt to existing route if equivalent).

**Layout and widgets:** Month selector, income/expense/net cash flow, remaining budget, upcoming bills, savings progress and account balances; expense breakdown and trend; privacy hide toggle.

**On load / read contract:** GET financial summary(period,currency) → income,expenses,transfers separately, balance by account, budget used/remaining, savings metrics and source ids; coverage.

**User actions → command and result:**
- Quick Log Expense/Income opens transaction form.
- Open budget/savings/bills.
- Change period/account filter.
- Ask AI for budget review → typed proposal.

**Validation and side effects:** Savings rate only when income positive; net worth requires assets/liabilities and valuations; no fake bank balance or guaranteed predictions.

**Page states:** No accounts setup; no transactions; currency groups; missing valuation warning.

**Acceptance test:** Salary and rent logged show actual month totals; transfer no income or expense inflation.



### FDS-11.02 — Accounts and balance reconciliation

**Suggested route:** `/finance/accounts` (adapt to existing route if equivalent).

**Layout and widgets:** Account cards cash/bank/wallet/credit/investment, type/currency/balance, account detail transaction list, reconciliation and archive.

**On load / read contract:** GET accounts with opening balance/date, current calculated balance, currency, type, active; signed balance movements and last reconciliation.

**User actions → command and result:**
- CreateAccount {name,type,currency,openingBalance,openingDate} → account.
- RecordAdjustment {accountId,amount,reason,date} → explicit ledger adjustment.
- ArchiveAccount → cannot accept new records; existing retained.

**Validation and side effects:** Opening balance not income; credit liabilities signed per documented convention; no direct overwrite after transactions without audit; no bank credentials.

**Page states:** No accounts; reconciliation difference; archived view.

**Acceptance test:** Set opening ₹1000, expense ₹100 → ₹900; adjustment records reason and history.



### FDS-11.03 — Transaction history and editor

**Suggested route:** `/finance/transactions` (adapt to existing route if equivalent).

**Layout and widgets:** Date grouped table/list, search and filters account/category/type/project, totals, add/edit drawer with amount/currency/date/category/payment method/note/receipt.

**On load / read contract:** GET transactions(cursor,from,to,accountId,categoryId,type,projectId) → id,type,amount,currency,date,account,category,note,projectId,version.

**User actions → command and result:**
- LogTransaction {type,accountId,categoryId,amount,currency,date,description,projectId?,receiptRef?,clientId} → transaction and updated balance.
- Edit {id,version,fields} → recalc old/new affected periods.
- Void/delete according to policy → audited correction.
- AddTransfer {from,to,amount,date} → atomic pairs; separate form.

**Validation and side effects:** Positive entered amount; direction derived from type; same-currency transfer atomic, cross-currency explicit amounts/rate if supported; validate ownership and account currency.

**Page states:** Validation/insufficient balance warning per policy; no transactions; duplicate retry recognized; no AI fabricated amounts.

**Acceptance test:** Record rent, groceries and transfer; filters and balances reconcile after edit.



### FDS-11.04 — Budgets and spending plan

**Suggested route:** `/finance/budgets` (adapt to existing route if equivalent).

**Layout and widgets:** Monthly/category budget editor, planned vs spent bars, remaining, upcoming recurring bills; compare prior periods, alerts and AI budget preview.

**On load / read contract:** GET budget(period) with lines/category,target,actual,remaining,version; transaction totals and recurrence forecasts separated.

**User actions → command and result:**
- CreateBudget {month,currency,lines[{categoryId,limit}],version?} → budget.
- Edit limit effective period/version.
- Copy previous budget → draft.
- Approve AIBudgetProposal → new version.

**Validation and side effects:** Budget actual only expense records; transfers excluded; overspend visible without shame; user controls target; no inferred guaranteed savings.

**Page states:** No budget; category unbudgeted; overspent; prior period unavailable.

**Acceptance test:** ₹2000 groceries limit, ₹120 recorded → ₹1880 remaining; edit limit changes plan not expense.



### FDS-11.05 — Bills and recurring income/expense

**Suggested route:** `/finance/bills` (adapt to existing route if equivalent).

**Layout and widgets:** Upcoming calendar/list, recurring rules, due date/expected amount and paid status, reminder toggle; overdue separate.

**On load / read contract:** GET bills/recurrences and forecast occurrences from selected interval; explicit actual transaction link.

**User actions → command and result:**
- CreateRule {type,account,category,expectedAmount,frequency,start,end?,reminder} → expected occurrences.
- MarkPaid/Received {billId,actualAmount,date,existingTransactionId?} → link existing or create confirmed transaction.
- Skip or reschedule occurrence.

**Validation and side effects:** Forecast not actual; auto-generation only if explicitly configured and clearly marked; unique occurrence prevents duplicate transaction; no actual payment execution.

**Page states:** Overdue, skipped, pending confirmation; no bills.

**Acceptance test:** Future rent appears due but not in actual expense; mark paid once and linked entry appears.



### FDS-11.06 — Savings goals and investments

**Suggested route:** `/finance/savings` (adapt to existing route if equivalent).

**Layout and widgets:** Savings goals with target/date/actual, contribution history; separate investment portfolio with SIP/FD/manual valuations and date, net worth summary.

**On load / read contract:** GET savings goals and contribution links, holdings/valuations with amount,currency,asOf,source, account refs.

**User actions → command and result:**
- CreateSavingsGoal {name,targetAmount,currency,targetDate} → goal.
- RecordContribution {goalId,existingTransferId or recordRef,amount,date} → link.
- LogInvestment {type,name,accountId,amount,date,transactionRef?}; UpdateValuation {amount,asOf}.
- Review progress → estimate from documented contributions not promised returns.

**Validation and side effects:** Savings transfers do not double-count funds; investment purchase may be asset movement, not expense by default; no trade/payment; manual values dated.

**Page states:** No holdings; stale valuation; no goal; target exceeded displayed.

**Acceptance test:** Move ₹1000 to savings account; savings goal +₹1000, overall net worth unchanged absent other changes.



### FDS-11.07 — Financial reports

**Suggested route:** `/finance/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Week/month/year/custom filters, income vs expense, savings trend, category breakdown, cash flow, budgets, project costs, net worth dated valuation; export.

**On load / read contract:** GET finance metrics grouped by currency/date/category; numerator/denominator, report date and valuation coverage.

**User actions → command and result:**
- Click chart → filtered transactions.
- Export authorized CSV/report.
- Generate financial review → draft recommendations/next actions.

**Validation and side effects:** Never sum mixed currencies without documented conversion; exclude transfers; avoid making individualized trades or return promises; financial data excluded from AI context if user denies.

**Page states:** Zero income: rate N/A; no prior period; missing valuation marker.

**Acceptance test:** Compare two calendar months and reconcile exact decimal totals from transactions.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.

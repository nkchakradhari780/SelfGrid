import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface AccountDto {
  id: string;
  name: string;
  accountType: string;
  currencyCode: string;
  balance: number;
}

interface TransactionDto {
  id: string;
  accountId: string;
  kind: string;
  category: string;
  amount: number;
  localDate: string;
  notes?: string | null;
}

interface BudgetProgressDto {
  id: string;
  category: string;
  year: number;
  month: number;
  limitAmount: number;
  spentAmount: number;
}

interface FinanceSummaryDto {
  year: number;
  month: number;
  totalBalance: number;
  totalIncome: number;
  totalExpense: number;
  netCashFlow: number;
}

@Component({
  selector: 'app-finance-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './finance.page.html',
  styleUrl: './finance.page.scss',
})
export class FinancePage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly accounts = signal<AccountDto[]>([]);
  readonly transactions = signal<TransactionDto[]>([]);
  readonly budgets = signal<BudgetProgressDto[]>([]);
  readonly summary = signal<FinanceSummaryDto | null>(null);
  readonly error = signal('');

  selectedMonthStr = new Date().toISOString().slice(0, 7);

  accountName = '';
  accountType = 'bank';
  initialBalance = 0;

  txAccountId = '';
  txKind = 'expense';
  txCategory = 'food';
  txAmount = 0;
  txDate = new Date().toISOString().slice(0, 10);
  txNotes = '';

  fromAccountId = '';
  toAccountId = '';
  transferAmount = 0;
  transferNotes = '';

  budgetCategory = 'food';
  budgetLimit = 5000;

  ngOnInit(): void {
    this.load();
  }

  private getYearMonth(): { year: number; month: number } {
    const [y, m] = this.selectedMonthStr.split('-').map(Number);
    const now = new Date();
    return {
      year: Number.isFinite(y) && y >= 2020 ? y : now.getUTCFullYear(),
      month: Number.isFinite(m) && m >= 1 && m <= 12 ? m : now.getUTCMonth() + 1,
    };
  }

  load(): void {
    const { year, month } = this.getYearMonth();
    this.http.get<AccountDto[]>(`${API_BASE_URL}/finance/accounts`).subscribe((res) => {
      this.accounts.set(res);
      if (res.length > 0 && !this.txAccountId) {
        this.txAccountId = res[0].id;
        this.fromAccountId = res[0].id;
        this.toAccountId = res[Math.min(1, res.length - 1)].id;
      }
    });
    this.http
      .get<FinanceSummaryDto>(`${API_BASE_URL}/finance/summary?year=${year}&month=${month}`)
      .subscribe((res) => this.summary.set(res));
    this.http
      .get<BudgetProgressDto[]>(`${API_BASE_URL}/finance/budgets?year=${year}&month=${month}`)
      .subscribe((res) => this.budgets.set(res));
    this.http
      .get<TransactionDto[]>(`${API_BASE_URL}/finance/transactions?year=${year}&month=${month}`)
      .subscribe((res) => this.transactions.set(res));
  }

  accountNameById(accountId: string): string {
    return this.accounts().find((a) => a.id === accountId)?.name ?? 'Account';
  }

  budgetPercent(b: BudgetProgressDto): number {
    if (b.limitAmount <= 0) return 0;
    return Math.min(100, Math.round((b.spentAmount / b.limitAmount) * 100));
  }

  createAccount(): void {
    if (!this.accountName.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/finance/accounts`, {
        name: this.accountName.trim(),
        accountType: this.accountType,
        initialBalance: this.initialBalance,
      })
      .subscribe({
        next: () => {
          this.accountName = '';
          this.initialBalance = 0;
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create account.'),
      });
  }

  recordTransaction(): void {
    if (!this.txAccountId || this.txAmount <= 0 || !this.txCategory.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/finance/transactions`, {
        accountId: this.txAccountId,
        kind: this.txKind,
        category: this.txCategory.trim(),
        amount: this.txAmount,
        localDate: this.txDate,
        notes: this.txNotes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.txAmount = 0;
          this.txNotes = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to record transaction.'),
      });
  }

  transfer(): void {
    if (!this.fromAccountId || !this.toAccountId || this.transferAmount <= 0) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/finance/transfers`, {
        fromAccountId: this.fromAccountId,
        toAccountId: this.toAccountId,
        amount: this.transferAmount,
        localDate: this.txDate,
        notes: this.transferNotes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.transferAmount = 0;
          this.transferNotes = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Transfer failed.'),
      });
  }

  upsertBudget(): void {
    if (!this.budgetCategory.trim() || this.budgetLimit <= 0) return;
    this.error.set('');
    const { year, month } = this.getYearMonth();
    this.http
      .post(`${API_BASE_URL}/finance/budgets`, {
        category: this.budgetCategory.trim(),
        year,
        month,
        limitAmount: this.budgetLimit,
      })
      .subscribe({
        next: () => this.load(),
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save budget.'),
      });
  }
}

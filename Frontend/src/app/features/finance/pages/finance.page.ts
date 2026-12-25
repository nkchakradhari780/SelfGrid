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
  accountName = '';
  initialBalance = 0;

  txAccountId = '';
  txKind = 'expense';
  txCategory = 'food';
  txAmount = 0;

  fromAccountId = '';
  toAccountId = '';
  transferAmount = 0;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<AccountDto[]>(`${API_BASE_URL}/finance/accounts`).subscribe((res) => {
      this.accounts.set(res);
      if (res.length > 0 && !this.txAccountId) {
        this.txAccountId = res[0].id;
        this.fromAccountId = res[0].id;
        this.toAccountId = res[Math.min(1, res.length - 1)].id;
      }
    });
  }

  createAccount(): void {
    if (!this.accountName.trim()) return;
    this.http
      .post(`${API_BASE_URL}/finance/accounts`, { name: this.accountName.trim(), initialBalance: this.initialBalance })
      .subscribe(() => {
        this.accountName = '';
        this.initialBalance = 0;
        this.load();
      });
  }

  recordTransaction(): void {
    if (!this.txAccountId || this.txAmount <= 0) return;
    this.http
      .post(`${API_BASE_URL}/finance/transactions`, {
        accountId: this.txAccountId,
        kind: this.txKind,
        category: this.txCategory,
        amount: this.txAmount,
        localDate: new Date().toISOString().slice(0, 10),
      })
      .subscribe(() => {
        this.txAmount = 0;
        this.load();
      });
  }

  transfer(): void {
    if (!this.fromAccountId || !this.toAccountId || this.transferAmount <= 0) return;
    this.http
      .post(`${API_BASE_URL}/finance/transfers`, {
        fromAccountId: this.fromAccountId,
        toAccountId: this.toAccountId,
        amount: this.transferAmount,
        localDate: new Date().toISOString().slice(0, 10),
      })
      .subscribe(() => {
        this.transferAmount = 0;
        this.load();
      });
  }
}

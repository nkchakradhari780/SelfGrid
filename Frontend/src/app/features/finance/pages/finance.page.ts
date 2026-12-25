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
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Finance</h1>
      <form (ngSubmit)="createAccount()" class="flex gap-2">
        <input [(ngModel)]="accountName" name="accountName" placeholder="Account name (e.g. Main Bank)..." required class="flex-1 rounded-lg border px-3 py-2 text-sm bg-transparent" />
        <input type="number" [(ngModel)]="initialBalance" name="initialBalance" class="w-32 rounded-lg border px-3 py-2 text-sm bg-transparent" />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Add</button>
      </form>
      <ul class="space-y-2">
        @for (a of accounts(); track a.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm">
            <span class="font-medium">{{ a.name }} ({{ a.accountType }})</span>
            <span class="font-semibold">{{ a.currencyCode }} {{ a.balance }}</span>
          </li>
        }
      </ul>
    </div>
  `,
})
export class FinancePage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly accounts = signal<AccountDto[]>([]);
  accountName = '';
  initialBalance = 0;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<AccountDto[]>(`${API_BASE_URL}/finance/accounts`).subscribe((res) => this.accounts.set(res));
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
}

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

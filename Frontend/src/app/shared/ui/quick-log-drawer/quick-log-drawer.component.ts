import { HttpClient } from '@angular/common/http';
import { Component, EventEmitter, OnInit, Output, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';

@Component({
  selector: 'app-quick-log-drawer',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './quick-log-drawer.component.html',
  styleUrl: './quick-log-drawer.component.scss',
})
export class QuickLogDrawerComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly selectedDate = inject(SelectedDateService);
  private readonly refreshBus = inject(RefreshBusService);

  @Output() closed = new EventEmitter<void>();

  readonly activeTab = signal<'task' | 'habit' | 'focus' | 'expense'>('task');
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly habits = signal<{ id: string; name: string }[]>([]);
  readonly accounts = signal<{ id: string; name: string }[]>([]);

  taskTitle = '';
  taskPriority = 'medium';
  taskDueDate = this.selectedDate.date();

  selectedHabitId = '';
  focusTitle = '';
  expenseAccountId = '';
  expenseCategory = 'food';
  expenseAmount = 0;

  ngOnInit(): void {
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/habits`).subscribe({
      next: (res) => {
        this.habits.set(res);
        if (res.length > 0) this.selectedHabitId = res[0].id;
      },
    });
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/finance/accounts`).subscribe({
      next: (res) => {
        this.accounts.set(res);
        if (res.length > 0) this.expenseAccountId = res[0].id;
      },
    });
  }

  submitTask(): void {
    if (!this.taskTitle.trim()) return;
    this.saving.set(true);
    this.error.set(null);
    this.http
      .post(`${API_BASE_URL}/tasks`, {
        title: this.taskTitle.trim(),
        priority: this.taskPriority,
        dueDate: this.taskDueDate || null,
      })
      .subscribe({
        next: () => this.finish(),
        error: (e) => this.fail(e, 'Could not create task.'),
      });
  }

  submitHabit(): void {
    if (!this.selectedHabitId) return;
    this.saving.set(true);
    this.error.set(null);
    this.http
      .post(`${API_BASE_URL}/habits/${this.selectedHabitId}/logs`, {
        localDate: this.selectedDate.date(),
        value: 1,
      })
      .subscribe({
        next: () => this.finish(),
        error: (e) => this.fail(e, 'Could not log habit.'),
      });
  }

  submitFocus(): void {
    if (!this.focusTitle.trim()) return;
    this.saving.set(true);
    this.error.set(null);
    this.http
      .post(`${API_BASE_URL}/focus/sessions`, { title: this.focusTitle.trim() })
      .subscribe({
        next: () => this.finish(),
        error: (e) => this.fail(e, 'Could not start focus session.'),
      });
  }

  submitExpense(): void {
    if (!this.expenseAccountId || this.expenseAmount <= 0) return;
    this.saving.set(true);
    this.error.set(null);
    this.http
      .post(`${API_BASE_URL}/finance/transactions`, {
        accountId: this.expenseAccountId,
        kind: 'expense',
        category: this.expenseCategory.trim() || 'general',
        amount: this.expenseAmount,
        localDate: this.selectedDate.date(),
      })
      .subscribe({
        next: () => this.finish(),
        error: (e) => this.fail(e, 'Could not log expense.'),
      });
  }

  private finish(): void {
    this.saving.set(false);
    this.refreshBus.notifyActivityChanged();
    this.closed.emit();
  }

  private fail(err: { error?: { detail?: string } }, fallback: string): void {
    this.saving.set(false);
    this.error.set(err?.error?.detail ?? fallback);
  }
}

import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import {
  TimeBudgetsResponseDto,
  TimeCategoryDto,
  TimeManagementService,
} from '../data-access/time-management.service';

@Component({
  selector: 'app-time-budgets-page',
  standalone: true,
  imports: [FormsModule, TmNavComponent],
  templateUrl: './time-budgets.page.html',
  styleUrl: './time-budgets.page.scss',
})
export class TimeBudgetsPage implements OnInit {
  readonly tm = inject(TimeManagementService);

  readonly data = signal<TimeBudgetsResponseDto | null>(null);
  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly statusMsg = signal('');
  readonly error = signal('');

  periodType: 'daily' | 'weekly' | 'monthly' = 'daily';
  anchorDate = new Date().toISOString().slice(0, 10);

  categoryId = '';
  kind: 'target' | 'limit' = 'target';
  minutes = 120;
  effectiveFrom = new Date().toISOString().slice(0, 10);
  countsDurationOnly = true;

  ngOnInit(): void {
    this.tm.listCategories().subscribe((cats) => {
      this.categories.set(cats);
      if (cats.length > 0 && !this.categoryId) {
        this.categoryId = cats.find((c) => c.slug === 'technical_learning')?.id ?? cats[0].id;
      }
    });
    this.load();
  }

  load(): void {
    this.error.set('');
    this.tm.listBudgets(this.periodType, this.anchorDate).subscribe({
      next: (res) => this.data.set(res),
      error: () => this.error.set('Could not load time budgets.'),
    });
  }

  saveBudget(): void {
    if (!this.categoryId || this.minutes < 1) return;
    this.error.set('');
    this.statusMsg.set('');
    this.tm
      .upsertBudget({
        categoryId: this.categoryId,
        periodType: this.periodType,
        kind: this.kind,
        minutes: this.minutes,
        effectiveFrom: this.effectiveFrom,
        countsDurationOnly: this.countsDurationOnly,
      })
      .subscribe({
        next: () => {
          this.statusMsg.set('Budget saved prospectively.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save budget.'),
      });
  }
}

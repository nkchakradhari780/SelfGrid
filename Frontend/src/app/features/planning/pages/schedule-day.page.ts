import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';
import { PlannerNavComponent } from '../components/planner-nav/planner-nav.component';
import {
  DailyScheduleDto,
  ScheduleBlockViewDto,
  SchedulingService,
} from '../data-access/scheduling.service';

@Component({
  selector: 'app-schedule-day-page',
  standalone: true,
  imports: [FormsModule, PlannerNavComponent],
  templateUrl: './schedule-day.page.html',
  styleUrl: './schedule-day.page.scss',
})
export class ScheduleDayPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly scheduling = inject(SchedulingService);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly day = signal<DailyScheduleDto | null>(null);

  priorityTitle = '';
  priorityRank = 1;
  replanTargetDate = '';

  constructor() {
    effect(() => {
      const d = this.selectedDate.date();
      if (!this.replanTargetDate) this.replanTargetDate = this.addDays(d, 1);
      this.load(d);
    });
  }

  ngOnInit(): void {
    const paramDate = this.route.snapshot.paramMap.get('date');
    if (paramDate) {
      this.selectedDate.setDate(paramDate);
    }
  }

  load(date = this.selectedDate.date()): void {
    this.loading.set(true);
    this.error.set(null);
    this.scheduling.getDay(date).subscribe({
      next: (res) => {
        this.day.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load daily schedule.');
        this.loading.set(false);
      },
    });
  }

  addPriority(): void {
    const title = this.priorityTitle.trim();
    const cur = this.day();
    if (!title || !cur) return;
    const items = [
      ...cur.priorities.map((p) => ({
        taskId: p.taskId,
        goalId: p.goalId,
        title: p.title,
        rank: p.rank,
      })),
      { title, rank: this.priorityRank },
    ];
    this.scheduling.setDailyPriorities(cur.date, items).subscribe({
      next: () => {
        this.priorityTitle = '';
        this.load();
      },
      error: (e) => this.error.set(e?.error?.detail ?? 'Could not save daily priority.'),
    });
  }

  setOutcome(block: ScheduleBlockViewDto, status: string): void {
    this.scheduling.setBlockOutcome(block.id, { status, expectedVersion: block.version }).subscribe({
      next: () => {
        this.load();
        this.refreshBus.notifyActivityChanged();
      },
      error: (e) => this.error.set(e?.error?.detail ?? 'Failed to update outcome.'),
    });
  }

  replanRemaining(action: 'Move' | 'Defer' | 'Excuse'): void {
    const cur = this.day();
    if (!cur) return;
    this.error.set(null);
    this.notice.set(null);
    this.scheduling
      .replan({
        fromDate: cur.date,
        targetDate: this.replanTargetDate || this.addDays(cur.date, 1),
        action,
        reason: `Day schedule ${action.toLowerCase()}`,
      })
      .subscribe({
        next: (res) => {
          this.notice.set(
            `Replan complete: ${res.movedCount} block(s) updated, ${res.unplacedCount} unplaced.`
          );
          this.load();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Replan failed.'),
      });
  }

  private addDays(dateStr: string, delta: number): string {
    const d = new Date(`${dateStr}T00:00:00`);
    d.setDate(d.getDate() + delta);
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  }
}

import { HttpClient } from '@angular/common/http';
import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';

interface PlanDto {
  id: string;
  title: string;
  horizon: string;
  startDate: string;
  endDate: string;
}

interface ScheduleBlockDto {
  id: string;
  title: string;
  lifeArea: string;
  date: string;
  startTime: string;
  endTime: string;
}

interface DailyCapacityDto {
  date: string;
  totalDayMinutes: number;
  protectedSleepMinutes: number;
  protectedWorkAndCommuteMinutes: number;
  plannedBlockMinutes: number;
  remainingFreeMinutes: number;
}

@Component({
  selector: 'app-planning-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './planning.page.html',
  styleUrl: './planning.page.scss',
})
export class PlanningPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly plans = signal<PlanDto[]>([]);
  readonly blocks = signal<ScheduleBlockDto[]>([]);
  readonly capacity = signal<DailyCapacityDto | null>(null);
  readonly error = signal<string | null>(null);

  title = '';
  horizon = 'weekly';

  selectedPlanId = '';
  blockTitle = '';
  blockArea = 'technical';
  blockStart = '07:30';
  blockEnd = '08:30';

  constructor() {
    effect(() => {
      const d = this.selectedDate.date();
      this.loadDay(d);
    });
  }

  ngOnInit(): void {
    this.loadPlans();
  }

  loadPlans(): void {
    this.http.get<PlanDto[]>(`${API_BASE_URL}/plans`).subscribe((res) => {
      this.plans.set(res);
      if (res.length > 0 && !this.selectedPlanId) this.selectedPlanId = res[0].id;
    });
  }

  loadDay(date = this.selectedDate.date()): void {
    this.http.get<ScheduleBlockDto[]>(`${API_BASE_URL}/plans/blocks?date=${date}`).subscribe((b) => this.blocks.set(b));
    this.http.get<DailyCapacityDto>(`${API_BASE_URL}/plans/capacity?date=${date}`).subscribe((c) => this.capacity.set(c));
  }

  createPlan(): void {
    if (!this.title.trim()) return;
    const start = new Date(`${this.selectedDate.date()}T00:00:00`);
    const end = new Date(start);
    end.setDate(start.getDate() + (this.horizon === 'daily' ? 0 : this.horizon === 'monthly' ? 29 : 6));
    this.http
      .post<PlanDto>(`${API_BASE_URL}/plans`, {
        title: this.title.trim(),
        horizon: this.horizon,
        startDate: start.toISOString().slice(0, 10),
        endDate: end.toISOString().slice(0, 10),
      })
      .subscribe((created) => {
        this.title = '';
        this.selectedPlanId = created.id;
        this.loadPlans();
      });
  }

  addBlock(): void {
    if (!this.selectedPlanId || !this.blockTitle.trim()) return;
    this.error.set(null);
    this.http
      .post(`${API_BASE_URL}/plans/${this.selectedPlanId}/blocks`, {
        title: this.blockTitle.trim(),
        lifeArea: this.blockArea,
        date: this.selectedDate.date(),
        startTime: `${this.blockStart}:00`,
        endTime: `${this.blockEnd}:00`,
      })
      .subscribe({
        next: () => {
          this.blockTitle = '';
          this.loadDay();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not add schedule block (conflict?).'),
      });
  }
}

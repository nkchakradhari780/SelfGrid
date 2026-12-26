import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';
import { DisciplineNavComponent } from '../components/discipline-nav/discipline-nav.component';
import { DailyChecklistDto, DisciplineService } from '../data-access/discipline.service';

@Component({
  selector: 'app-discipline-today-page',
  standalone: true,
  imports: [FormsModule, RouterLink, DisciplineNavComponent],
  templateUrl: './discipline-today.page.html',
  styleUrl: './discipline-today.page.scss',
})
export class DisciplineTodayPage implements OnInit {
  private readonly discipline = inject(DisciplineService);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly checklist = signal<DailyChecklistDto | null>(null);

  observedMinutesMap: Record<string, number | undefined> = {};

  constructor() {
    effect(() => {
      const d = this.selectedDate.date();
      this.load(d);
    });
  }

  ngOnInit(): void {}

  load(date = this.selectedDate.date()): void {
    this.loading.set(true);
    this.error.set(null);
    this.discipline.getTodayChecklist(date).subscribe({
      next: (res) => {
        this.checklist.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load dual checklist.');
        this.loading.set(false);
      },
    });
  }

  checkIn(occurrenceId: string, status: string): void {
    const mins = this.observedMinutesMap[occurrenceId];
    this.discipline
      .checkInOccurrence(occurrenceId, {
        status,
        observedMinutes: mins,
        logIncidentOnBreach: status === 'BreachOccurred',
      })
      .subscribe({
        next: () => {
          this.load();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Check-in failed.'),
      });
  }
}

import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import {
  TimeCategoryDto,
  TimeLogDto,
  TimeManagementService,
} from '../data-access/time-management.service';

@Component({
  selector: 'app-time-logs-page',
  standalone: true,
  imports: [FormsModule, TmNavComponent],
  templateUrl: './time-logs.page.html',
  styleUrl: './time-logs.page.scss',
})
export class TimeLogsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly tm = inject(TimeManagementService);
  protected readonly Math = Math;

  readonly logs = signal<TimeLogDto[]>([]);
  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly tasks = signal<{ id: string; title: string }[]>([]);
  readonly projects = signal<{ id: string; name: string }[]>([]);
  readonly skills = signal<{ id: string; name: string }[]>([]);
  readonly editingId = signal<string | null>(null);
  readonly statusMsg = signal('');
  readonly error = signal('');

  filterFrom = '';
  filterTo = '';
  filterCategoryId = '';
  filterPrecision = '';

  title = '';
  precisionMode: 'Interval' | 'DurationOnly' = 'Interval';
  localDate = new Date().toISOString().slice(0, 10);
  startTime = '09:00';
  endTime = '10:00';
  durationMinutes = 45;
  categoryId = '';
  taskId = '';
  projectId = '';
  skillId = '';
  notes = '';

  editTitle = '';
  editDurationMinutes = 30;
  editCategoryId = '';
  editNotes = '';

  ngOnInit(): void {
    this.tm.listCategories(true).subscribe((cats) => {
      this.categories.set(cats);
      if (cats.length > 0 && !this.categoryId) {
        this.categoryId = cats.find((c) => c.slug === 'technical_learning')?.id ?? cats[0].id;
      }
    });
    this.http.get<{ id: string; title: string }[]>(`${API_BASE_URL}/tasks`).subscribe((t) => this.tasks.set(t));
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/projects`).subscribe((p) => this.projects.set(p));
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/learning/skills`).subscribe((s) => this.skills.set(s));
    this.load();
  }

  load(): void {
    this.tm
      .listLogs({
        from: this.filterFrom || undefined,
        to: this.filterTo || undefined,
        categoryId: this.filterCategoryId || undefined,
        precisionMode: this.filterPrecision || undefined,
      })
      .subscribe((res) => this.logs.set(res));
  }

  categoryName(id?: string | null): string {
    if (!id) return 'Unclassified';
    return this.categories().find((c) => c.id === id)?.name ?? 'Category';
  }

  create(): void {
    if (!this.title.trim()) return;
    this.error.set('');
    this.statusMsg.set('');

    if (this.precisionMode === 'Interval') {
      const start = new Date(`${this.localDate}T${this.startTime}:00`);
      const end = new Date(`${this.localDate}T${this.endTime}:00`);
      if (isNaN(start.getTime()) || isNaN(end.getTime()) || end <= start) {
        this.error.set('End time must be after start time.');
        return;
      }
      this.tm
        .createLog({
          title: this.title.trim(),
          precisionMode: 'Interval',
          startUtc: start.toISOString(),
          endUtc: end.toISOString(),
          primaryCategoryId: this.categoryId || null,
          taskId: this.taskId || null,
          projectId: this.projectId || null,
          skillId: this.skillId || null,
          notes: this.notes.trim() || null,
          clientId: crypto.randomUUID(),
        })
        .subscribe({
          next: (res) => {
            this.title = '';
            this.notes = '';
            this.statusMsg.set(res.overlapDetected ? 'Interval logged (overlap detected).' : 'Time log saved.');
            this.load();
          },
          error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save log.'),
        });
    } else {
      this.tm
        .createLog({
          title: this.title.trim(),
          precisionMode: 'DurationOnly',
          localDate: this.localDate,
          durationMinutes: this.durationMinutes,
          primaryCategoryId: this.categoryId || null,
          taskId: this.taskId || null,
          projectId: this.projectId || null,
          skillId: this.skillId || null,
          notes: this.notes.trim() || null,
          clientId: crypto.randomUUID(),
        })
        .subscribe({
          next: () => {
            this.title = '';
            this.notes = '';
            this.statusMsg.set('Duration-only report saved.');
            this.load();
          },
          error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save duration log.'),
        });
    }
  }

  startEdit(log: TimeLogDto): void {
    this.editingId.set(log.id);
    this.editTitle = log.title;
    this.editDurationMinutes = Math.max(1, Math.round(log.durationSeconds / 60));
    this.editCategoryId = log.primaryCategoryId ?? '';
    this.editNotes = log.notes ?? '';
  }

  saveEdit(log: TimeLogDto): void {
    this.tm
      .updateLog(log.id, {
        title: this.editTitle.trim(),
        durationMinutes: log.precisionMode === 'DurationOnly' ? this.editDurationMinutes : undefined,
        primaryCategoryId: this.editCategoryId || null,
        notes: this.editNotes,
        expectedVersion: log.version,
      })
      .subscribe({
        next: () => {
          this.editingId.set(null);
          this.statusMsg.set('Log updated.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Update failed.'),
      });
  }

  remove(log: TimeLogDto): void {
    this.tm.deleteLog(log.id, log.version).subscribe({
      next: () => {
        this.statusMsg.set('Log deleted and projections reconciled.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? 'Delete failed.'),
    });
  }

  exportCsv(): void {
    const header = ['Date', 'Title', 'PrecisionMode', 'Category', 'DurationMinutes', 'Source'].join(',');
    const rows = this.logs().map((l) =>
      [
        l.localDate,
        `"${l.title.replace(/"/g, '""')}"`,
        l.precisionMode,
        `"${this.categoryName(l.primaryCategoryId).replace(/"/g, '""')}"`,
        Math.round(l.durationSeconds / 60),
        l.source,
      ].join(',')
    );
    const blob = new Blob([[header, ...rows].join('\n')], { type: 'text/csv;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `selfgrid-time-logs-${new Date().toISOString().slice(0, 10)}.csv`;
    a.click();
    URL.revokeObjectURL(url);
  }
}

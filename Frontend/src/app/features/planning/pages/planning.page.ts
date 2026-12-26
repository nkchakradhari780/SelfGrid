import { Component, OnInit, computed, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';
import { PlannerNavComponent } from '../components/planner-nav/planner-nav.component';
import {
  DraftPreviewDto,
  ScheduleBlockViewDto,
  ScheduleTemplateDetailDto,
  SchedulingService,
  UnscheduledTaskItemDto,
  WeeklyScheduleDto,
} from '../data-access/scheduling.service';

@Component({
  selector: 'app-planning-page',
  standalone: true,
  imports: [FormsModule, RouterLink, PlannerNavComponent],
  templateUrl: './planning.page.html',
  styleUrl: './planning.page.scss',
})
export class PlanningPage implements OnInit {
  private readonly scheduling = inject(SchedulingService);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly week = signal<WeeklyScheduleDto | null>(null);
  readonly templates = signal<ScheduleTemplateDetailDto[]>([]);
  readonly preview = signal<DraftPreviewDto | null>(null);

  readonly weekStart = computed(() => this.mondayOf(this.selectedDate.date()));

  // Draft creation / Block add inputs
  selectedTemplateId = '';
  draftTitle = '';
  blockDate = '';
  blockTitle = '';
  blockArea = 'learning';
  blockKind = 'Flexible';
  blockStart = '19:00';
  blockEnd = '20:00';

  constructor() {
    effect(() => {
      const ws = this.weekStart();
      if (!this.blockDate) this.blockDate = this.selectedDate.date();
      this.loadWeek(ws);
    });
  }

  ngOnInit(): void {
    this.scheduling.listTemplates(false).subscribe({
      next: (list) => {
        this.templates.set(list);
        const def = list.find((t) => t.template.isDefault) ?? list[0];
        if (def && !this.selectedTemplateId) this.selectedTemplateId = def.template.id;
      },
    });
  }

  loadWeek(ws = this.weekStart()): void {
    this.loading.set(true);
    this.error.set(null);
    this.scheduling.getWeek(ws).subscribe({
      next: (res) => {
        this.week.set(res);
        this.loading.set(false);
        this.preview.set(null);
        if (!this.blockDate || this.blockDate < res.weekStart || this.blockDate > res.weekEnd) {
          this.blockDate = res.weekStart;
        }
      },
      error: () => {
        this.error.set('Could not load weekly schedule.');
        this.loading.set(false);
      },
    });
  }

  shiftWeek(deltaDays: number): void {
    const dt = new Date(`${this.weekStart()}T00:00:00`);
    dt.setDate(dt.getDate() + deltaDays);
    this.selectedDate.setDate(this.toIso(dt));
  }

  createDraft(): void {
    const w = this.week();
    if (!w) return;
    this.error.set(null);
    this.notice.set(null);
    this.scheduling
      .createDraft({
        title: this.draftTitle.trim() || `Week of ${w.weekStart}`,
        startDate: w.weekStart,
        endDate: w.weekEnd,
        horizon: 'weekly',
        templateId: this.selectedTemplateId || undefined,
        copyFromPlanId: !this.selectedTemplateId ? w.activePublishedPlan?.id : undefined,
      })
      .subscribe({
        next: () => {
          this.draftTitle = '';
          this.notice.set('Draft week created. Add blocks or click Preview Changes before publishing.');
          this.loadWeek();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not create schedule draft.'),
      });
  }

  addDraftBlock(): void {
    const draft = this.week()?.activeDraftPlan;
    if (!draft || !this.blockTitle.trim()) return;
    this.error.set(null);
    this.scheduling
      .addDraftBlock(draft.id, {
        title: this.blockTitle.trim(),
        lifeArea: this.blockArea,
        blockKind: this.blockKind,
        date: this.blockDate || this.weekStart(),
        startTime: `${this.blockStart}:00`,
        endTime: `${this.blockEnd}:00`,
      })
      .subscribe({
        next: () => {
          this.blockTitle = '';
          this.loadWeek();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not add draft block.'),
      });
  }

  slotTaskIntoDraft(task: UnscheduledTaskItemDto): void {
    const draft = this.week()?.activeDraftPlan;
    if (!draft) {
      this.error.set('Create a Draft Week first so you can review and publish task slots.');
      return;
    }
    const est = Math.min(180, Math.max(15, task.estimatedMinutes || 30));
    const endHour = 19 + Math.floor(est / 60);
    const endMin = est % 60;
    const endStr = `${String(Math.min(23, endHour)).padStart(2, '0')}:${String(endMin).padStart(2, '0')}:00`;
    this.error.set(null);
    this.scheduling
      .addDraftBlock(draft.id, {
        title: task.title,
        lifeArea: task.lifeArea || 'tasks',
        blockKind: 'Flexible',
        date: this.blockDate || this.weekStart(),
        startTime: '19:00:00',
        endTime: endStr,
        taskId: task.id,
        goalId: task.goalId,
        projectId: task.projectId,
      })
      .subscribe({
        next: () => {
          this.notice.set(`Slotted "${task.title}" into draft on ${this.blockDate || this.weekStart()}.`);
          this.loadWeek();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Time conflict when slotting task.'),
      });
  }

  deleteDraftBlock(block: ScheduleBlockViewDto): void {
    this.scheduling.deleteDraftBlock(block.planId, block.id).subscribe({
      next: () => this.loadWeek(),
      error: (e) => this.error.set(e?.error?.detail ?? 'Failed to remove draft block.'),
    });
  }

  previewChanges(): void {
    const draft = this.week()?.activeDraftPlan;
    if (!draft) return;
    this.error.set(null);
    this.scheduling.previewDraft(draft.id).subscribe({
      next: (res) => this.preview.set(res),
      error: (e) => this.error.set(e?.error?.detail ?? 'Preview failed.'),
    });
  }

  publishDraft(): void {
    const p = this.preview();
    if (!p || !p.canPublish) return;
    this.error.set(null);
    this.scheduling
      .publishDraft(p.planId, { expectedVersion: p.planVersion, diffHash: p.diffHash })
      .subscribe({
        next: () => {
          this.preview.set(null);
          this.notice.set('Schedule draft published!');
          this.loadWeek();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Publish failed due to conflict or version mismatch.'),
      });
  }

  setOutcome(block: ScheduleBlockViewDto, status: string): void {
    this.scheduling
      .setBlockOutcome(block.id, { status, expectedVersion: block.version })
      .subscribe({
        next: () => {
          this.loadWeek();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not update block outcome.'),
      });
  }

  moveTomorrow(block: ScheduleBlockViewDto): void {
    const nextDate = this.addDays(block.date, 1);
    this.scheduling
      .replan({
        fromDate: block.date,
        targetDate: nextDate,
        blockIds: [block.id],
        action: 'Move',
        reason: 'Carryover to next day',
      })
      .subscribe({
        next: (res) => {
          this.notice.set(
            res.movedCount > 0
              ? `Moved "${block.title}" to ${nextDate}.`
              : `No free slot found on ${nextDate}.`
          );
          this.loadWeek();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Carryover move failed.'),
      });
  }

  hours(mins: number): string {
    return `${(mins / 60).toFixed(1)}h`;
  }

  private mondayOf(dateStr: string): string {
    const d = new Date(`${dateStr}T00:00:00`);
    const day = d.getDay();
    const diff = day === 0 ? -6 : 1 - day;
    d.setDate(d.getDate() + diff);
    return this.toIso(d);
  }

  private addDays(dateStr: string, delta: number): string {
    const d = new Date(`${dateStr}T00:00:00`);
    d.setDate(d.getDate() + delta);
    return this.toIso(d);
  }

  private toIso(d: Date): string {
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${y}-${m}-${day}`;
  }
}

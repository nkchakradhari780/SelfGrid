import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PlannerNavComponent } from '../components/planner-nav/planner-nav.component';
import {
  ScheduleTemplateDetailDto,
  SchedulingService,
} from '../data-access/scheduling.service';

@Component({
  selector: 'app-schedule-templates-page',
  standalone: true,
  imports: [FormsModule, PlannerNavComponent],
  templateUrl: './schedule-templates.page.html',
  styleUrl: './schedule-templates.page.scss',
})
export class ScheduleTemplatesPage implements OnInit {
  private readonly scheduling = inject(SchedulingService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly templates = signal<ScheduleTemplateDetailDto[]>([]);

  name = '';
  description = '';
  isDefault = false;

  selectedTemplateId = '';
  ruleTitle = '';
  ruleArea = 'learning';
  ruleKind = 'Flexible';
  ruleWeekdays = '1,2,3,4,5';
  ruleStart = '07:00';
  ruleEnd = '08:00';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.scheduling.listTemplates(true).subscribe({
      next: (list) => {
        this.templates.set(list);
        if (!this.selectedTemplateId && list.length > 0) {
          this.selectedTemplateId = list[0].template.id;
        }
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load schedule templates.');
        this.loading.set(false);
      },
    });
  }

  createTemplate(): void {
    if (!this.name.trim()) return;
    this.error.set(null);
    this.scheduling
      .createTemplate({
        name: this.name.trim(),
        description: this.description.trim() || undefined,
        isDefault: this.isDefault,
      })
      .subscribe({
        next: (created) => {
          this.name = '';
          this.description = '';
          this.selectedTemplateId = created.id;
          this.load();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Failed to create template.'),
      });
  }

  addRule(): void {
    if (!this.selectedTemplateId || !this.ruleTitle.trim()) return;
    this.error.set(null);
    this.scheduling
      .addTemplateRule(this.selectedTemplateId, {
        title: this.ruleTitle.trim(),
        lifeArea: this.ruleArea,
        blockKind: this.ruleKind,
        weekdaysCsv: this.ruleWeekdays,
        startTime: `${this.ruleStart}:00`,
        endTime: `${this.ruleEnd}:00`,
      })
      .subscribe({
        next: () => {
          this.ruleTitle = '';
          this.load();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Failed to add rule.'),
      });
  }

  toggleStatus(t: ScheduleTemplateDetailDto): void {
    const next = t.template.status === 'active' ? 'archived' : 'active';
    this.scheduling.setTemplateStatus(t.template.id, next).subscribe(() => this.load());
  }
}

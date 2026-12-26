import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DisciplineNavComponent } from '../components/discipline-nav/discipline-nav.component';
import { AvoidanceRuleViewDto, DisciplineService } from '../data-access/discipline.service';

@Component({
  selector: 'app-avoid-list-page',
  standalone: true,
  imports: [FormsModule, DisciplineNavComponent],
  templateUrl: './avoid-list.page.html',
  styleUrl: './avoid-list.page.scss',
})
export class AvoidListPage implements OnInit {
  private readonly discipline = inject(DisciplineService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly rules = signal<AvoidanceRuleViewDto[]>([]);

  title = '';
  purpose = '';
  lifeArea = 'habits';
  ruleType = 'ObserveOnly';
  targetMinutes: number | undefined = 30;
  windowStart = '07:00';
  windowEnd = '09:00';
  weekdaysCsv = '1,2,3,4,5,6,7';
  replacementAction = '';
  penaltyEnabled = false;
  penaltyMode = 'ObserveOnly';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.discipline.listRules(true).subscribe({
      next: (list) => {
        this.rules.set(list);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load avoidance rules.');
        this.loading.set(false);
      },
    });
  }

  createRule(): void {
    if (!this.title.trim()) return;
    this.error.set(null);
    this.discipline
      .createRule({
        title: this.title.trim(),
        purpose: this.purpose.trim() || undefined,
        lifeArea: this.lifeArea,
        ruleType: this.ruleType,
        targetMinutes: this.ruleType === 'DurationUpperLimit' ? this.targetMinutes ?? 30 : undefined,
        windowStartTime: this.ruleType === 'ProtectedWindow' ? `${this.windowStart}:00` : undefined,
        windowEndTime: this.ruleType === 'ProtectedWindow' ? `${this.windowEnd}:00` : undefined,
        weekdaysCsv: this.weekdaysCsv,
        replacementAction: this.replacementAction.trim() || undefined,
        penaltyEnabled: this.penaltyEnabled,
        penaltyMode: this.penaltyEnabled ? this.penaltyMode : 'ObserveOnly',
      })
      .subscribe({
        next: () => {
          this.title = '';
          this.purpose = '';
          this.replacementAction = '';
          this.load();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not create avoidance rule.'),
      });
  }

  togglePause(item: AvoidanceRuleViewDto): void {
    const next = item.rule.status === 'active' ? 'paused' : 'active';
    this.discipline
      .updateRule(item.rule.id, { status: next, expectedVersion: item.rule.version })
      .subscribe(() => this.load());
  }

  archiveRule(item: AvoidanceRuleViewDto): void {
    this.discipline
      .updateRule(item.rule.id, { status: 'archived', expectedVersion: item.rule.version })
      .subscribe(() => this.load());
  }
}

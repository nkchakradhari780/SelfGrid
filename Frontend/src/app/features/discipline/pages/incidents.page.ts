import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SelectedDateService } from '../../../core/state/selected-date.service';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { DisciplineNavComponent } from '../components/discipline-nav/discipline-nav.component';
import {
  AvoidanceRuleViewDto,
  BreachAssessmentDto,
  DisciplineService,
  DisruptionIncidentDto,
  EvaluateIncidentDto,
} from '../data-access/discipline.service';

@Component({
  selector: 'app-incidents-page',
  standalone: true,
  imports: [FormsModule, DisciplineNavComponent],
  templateUrl: './incidents.page.html',
  styleUrl: './incidents.page.scss',
})
export class IncidentsPage implements OnInit {
  private readonly discipline = inject(DisciplineService);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly incidents = signal<DisruptionIncidentDto[]>([]);
  readonly rules = signal<AvoidanceRuleViewDto[]>([]);
  readonly evaluation = signal<EvaluateIncidentDto | null>(null);

  filterClassification = '';

  title = '';
  localDate = '';
  category = 'social_media';
  classification = 'Uncertain';
  precisionMode = 'DurationOnly';
  durationMinutes: number | undefined = 20;
  ruleId = '';
  description = '';
  triggerNotes = '';

  ngOnInit(): void {
    this.localDate = this.selectedDate.date();
    this.discipline.listRules(false).subscribe({ next: (r) => this.rules.set(r) });
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.discipline
      .listIncidents({
        classification: this.filterClassification || undefined,
      })
      .subscribe({
        next: (list) => {
          this.incidents.set(list);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Could not load disruption history.');
          this.loading.set(false);
        },
      });
  }

  reportIncident(): void {
    if (!this.title.trim()) return;
    this.error.set(null);
    this.notice.set(null);
    this.discipline
      .createIncident({
        title: this.title.trim(),
        localDate: this.localDate || this.selectedDate.date(),
        precisionMode: this.precisionMode,
        durationMinutes: this.precisionMode !== 'Unknown' ? this.durationMinutes : undefined,
        category: this.category,
        description: this.description.trim() || undefined,
        triggerNotes: this.triggerNotes.trim() || undefined,
        classification: this.classification,
        ruleId: this.ruleId || undefined,
      })
      .subscribe({
        next: () => {
          this.title = '';
          this.description = '';
          this.triggerNotes = '';
          this.notice.set('Disruption incident logged.');
          this.load();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not report incident.'),
      });
  }

  evaluate(inc: DisruptionIncidentDto): void {
    this.error.set(null);
    this.discipline.evaluateIncident(inc.id).subscribe({
      next: (res) => {
        this.evaluation.set(res);
        this.load();
      },
      error: (e) => this.error.set(e?.error?.detail ?? 'Evaluation failed.'),
    });
  }

  confirmCandidate(a: BreachAssessmentDto): void {
    this.error.set(null);
    this.discipline
      .confirmAssessment(a.id, {
        expectedVersion: a.version,
        evidenceHash: a.evidenceHash,
        idempotencyKey: `ui-${a.id}-${a.version}`,
      })
      .subscribe({
        next: (res) => {
          this.notice.set(
            `Assessment confirmed. Day Gross +${res.dayGrossEarnedXp} XP · Applied -${res.dayAppliedDeductionXp} XP (Cap ${res.dayCapXp}) · Net ${res.dayNetXp} XP.`
          );
          this.evaluation.set(null);
          this.load();
          this.refreshBus.notifyActivityChanged();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Confirmation failed.'),
      });
  }

  dismissCandidate(a: BreachAssessmentDto): void {
    this.discipline
      .dismissAssessment(a.id, {
        expectedVersion: a.version,
        reason: 'Dismissed as neutral by user review',
      })
      .subscribe({
        next: () => {
          this.evaluation.set(null);
          this.load();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Dismiss failed.'),
      });
  }

  voidIncident(inc: DisruptionIncidentDto): void {
    this.discipline.voidIncident(inc.id).subscribe({
      next: () => {
        this.notice.set('Incident voided and any applied XP charge refunded.');
        this.evaluation.set(null);
        this.load();
        this.refreshBus.notifyActivityChanged();
      },
      error: (e) => this.error.set(e?.error?.detail ?? 'Void failed.'),
    });
  }
}

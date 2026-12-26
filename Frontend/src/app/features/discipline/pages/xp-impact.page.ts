import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DisciplineNavComponent } from '../components/discipline-nav/discipline-nav.component';
import {
  DisciplineService,
  XpImpactPolicyDto,
  XpLedgerPageDto,
} from '../data-access/discipline.service';

@Component({
  selector: 'app-xp-impact-page',
  standalone: true,
  imports: [FormsModule, DisciplineNavComponent],
  templateUrl: './xp-impact.page.html',
  styleUrl: './xp-impact.page.scss',
})
export class XpImpactSettingsPage implements OnInit {
  private readonly discipline = inject(DisciplineService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly notice = signal<string | null>(null);
  readonly policy = signal<XpImpactPolicyDto | null>(null);
  readonly history = signal<XpImpactPolicyDto[]>([]);
  readonly ledger = signal<XpLedgerPageDto | null>(null);

  isEnabled = false;
  maxDailyDeductionXp = 40;
  maxDailyFractionPercent = 30;
  maxGroupDeductionXp = 20;
  effectiveFrom = '';

  entryTypeFilter = '';

  ngOnInit(): void {
    this.effectiveFrom = this.todayIso();
    this.loadPolicy();
    this.loadLedger();
  }

  loadPolicy(): void {
    this.discipline.getImpactPolicy().subscribe({
      next: (res) => {
        const p = res.activeOrDefaultPolicy;
        this.policy.set(p);
        this.history.set(res.history);
        this.isEnabled = p.isEnabled;
        this.maxDailyDeductionXp = p.maxDailyDeductionXp;
        this.maxDailyFractionPercent = p.maxDailyFractionPercent;
        this.maxGroupDeductionXp = p.maxGroupDeductionXp;
      },
      error: () => this.error.set('Could not load XP impact policy.'),
    });
  }

  loadLedger(): void {
    this.loading.set(true);
    this.discipline.getLedger(this.entryTypeFilter || undefined).subscribe({
      next: (res) => {
        this.ledger.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load XP ledger.');
        this.loading.set(false);
      },
    });
  }

  savePolicy(): void {
    this.error.set(null);
    this.notice.set(null);
    this.discipline
      .updateImpactPolicy({
        isEnabled: this.isEnabled,
        maxDailyDeductionXp: this.maxDailyDeductionXp,
        maxDailyFractionPercent: this.maxDailyFractionPercent,
        maxGroupDeductionXp: this.maxGroupDeductionXp,
        effectiveFrom: this.effectiveFrom || undefined,
      })
      .subscribe({
        next: (saved) => {
          this.notice.set(
            `Saved prospective policy v${saved.policyVersion} (${saved.isEnabled ? 'Enabled' : 'Disabled'} from ${saved.effectiveFrom}).`
          );
          this.loadPolicy();
        },
        error: (e) => this.error.set(e?.error?.detail ?? 'Could not save policy.'),
      });
  }

  private todayIso(): string {
    const d = new Date();
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  }
}

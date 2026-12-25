import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class SelectedDateService {
  readonly date = signal<string>(todayIso());

  setDate(isoDate: string): void {
    if (isoDate) this.date.set(isoDate);
  }

  prevDay(): void {
    this.shiftDays(-1);
  }

  nextDay(): void {
    this.shiftDays(1);
  }

  goToday(): void {
    this.date.set(todayIso());
  }

  private shiftDays(delta: number): void {
    const d = new Date(`${this.date()}T00:00:00`);
    d.setDate(d.getDate() + delta);
    this.date.set(toIsoDate(d));
  }
}

function todayIso(): string {
  return toIsoDate(new Date());
}

function toIsoDate(d: Date): string {
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}-${m}-${day}`;
}

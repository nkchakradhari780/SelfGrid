import { SelectedDateService } from './selected-date.service';

describe('SelectedDateService', () => {
  it('shifts dates cleanly across prevDay and nextDay', () => {
    const svc = new SelectedDateService();
    svc.setDate('2026-12-25');
    expect(svc.date()).toBe('2026-12-25');

    svc.prevDay();
    expect(svc.date()).toBe('2026-12-24');

    svc.nextDay();
    expect(svc.date()).toBe('2026-12-25');
  });
});

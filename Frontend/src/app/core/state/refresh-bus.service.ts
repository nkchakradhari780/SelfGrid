import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class RefreshBusService {
  private readonly _activityChanged$ = new Subject<void>();
  readonly activityChanged$ = this._activityChanged$.asObservable();

  notifyActivityChanged(): void {
    this._activityChanged$.next();
  }
}

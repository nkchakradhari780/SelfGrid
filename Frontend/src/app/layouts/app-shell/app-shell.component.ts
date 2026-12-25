import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { API_BASE_URL } from '../../core/config/api.config';
import { SelectedDateService } from '../../core/state/selected-date.service';
import { QuickLogDrawerComponent } from '../../shared/ui/quick-log-drawer/quick-log-drawer.component';
import { ToastContainerComponent } from '../../shared/ui/toast/toast-container.component';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, FormsModule, QuickLogDrawerComponent, ToastContainerComponent],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss',
})
export class AppShellComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  readonly auth = inject(AuthService);
  readonly selectedDate = inject(SelectedDateService);
  readonly darkMode = signal(false);
  readonly mobileNavOpen = signal(false);
  readonly quickLogOpen = signal(false);
  readonly unreadCount = signal(0);

  searchQuery = '';

  ngOnInit(): void {
    this.http
      .get<unknown[]>(`${API_BASE_URL}/notifications?unreadOnly=true`)
      .subscribe({ next: (items) => this.unreadCount.set(items.length) });
  }

  toggleTheme(): void {
    this.darkMode.update((v) => !v);
  }

  submitSearch(): void {
    const q = this.searchQuery.trim();
    void this.router.navigate(['/activity'], { queryParams: q ? { q } : {} });
  }
}

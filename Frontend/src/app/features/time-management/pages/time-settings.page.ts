import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import { TimeCategoryDto, TimeManagementService } from '../data-access/time-management.service';

@Component({
  selector: 'app-time-settings-page',
  standalone: true,
  imports: [FormsModule, RouterLink, TmNavComponent],
  templateUrl: './time-settings.page.html',
  styleUrl: './time-settings.page.scss',
})
export class TimeSettingsPage implements OnInit {
  private readonly tm = inject(TimeManagementService);

  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly statusMsg = signal('');
  readonly error = signal('');

  name = '';
  lifeArea = 'learning';
  parentId = '';
  displayColor = '#4f46e5';
  isPrivate = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.tm.listCategories(true).subscribe((res) => this.categories.set(res));
  }

  create(): void {
    if (!this.name.trim()) return;
    this.error.set('');
    this.tm
      .createCategory({
        name: this.name.trim(),
        lifeArea: this.lifeArea,
        parentId: this.parentId || null,
        displayColor: this.displayColor,
        isPrivate: this.isPrivate,
      })
      .subscribe({
        next: () => {
          this.name = '';
          this.isPrivate = false;
          this.statusMsg.set('Category created.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create category.'),
      });
  }

  toggleArchive(cat: TimeCategoryDto): void {
    this.tm
      .updateCategory(cat.id, { isArchived: !cat.isArchived, expectedVersion: cat.version })
      .subscribe(() => this.load());
  }

  togglePrivate(cat: TimeCategoryDto): void {
    this.tm
      .updateCategory(cat.id, { isPrivate: !cat.isPrivate, expectedVersion: cat.version })
      .subscribe(() => this.load());
  }
}

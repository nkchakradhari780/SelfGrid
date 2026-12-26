import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-discipline-nav',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './discipline-nav.component.html',
  styleUrl: './discipline-nav.component.scss',
})
export class DisciplineNavComponent {}

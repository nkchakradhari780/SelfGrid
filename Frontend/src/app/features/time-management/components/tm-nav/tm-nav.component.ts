import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-tm-nav',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './tm-nav.component.html',
  styleUrl: './tm-nav.component.scss',
})
export class TmNavComponent {}

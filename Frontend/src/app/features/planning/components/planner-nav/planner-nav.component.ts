import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-planner-nav',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './planner-nav.component.html',
  styleUrl: './planner-nav.component.scss',
})
export class PlannerNavComponent {}

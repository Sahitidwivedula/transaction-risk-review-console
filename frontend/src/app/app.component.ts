import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="topbar">
      <div class="page-shell" style="padding:0;">
        <h1 style="margin:0;font-size:30px;">Transaction Risk Review Console</h1>
        <p style="margin:8px 0 0;color:#d7edf3;max-width:760px;">
          Banking-style analyst workflow for reviewing flagged transactions, documenting decisions, and generating AI-assisted risk summaries.
        </p>
        <nav class="nav">
          <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Dashboard</a>
          <a routerLink="/transactions" routerLinkActive="active">Review Queue</a>
        </nav>
      </div>
    </header>
    <main class="page-shell">
      <router-outlet />
    </main>
  `
})
export class AppComponent {}

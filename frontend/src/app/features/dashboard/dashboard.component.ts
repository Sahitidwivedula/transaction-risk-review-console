import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { catchError, Observable, of } from 'rxjs';
import { DashboardSummary } from '../../core/models/transaction.model';
import { TransactionService } from '../../core/services/transaction.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [AsyncPipe, RouterLink, CurrencyPipe],
  template: `
    <section class="grid" style="gap:22px;">
      <div>
        <h2 style="margin-bottom:6px;">Risk Operations Dashboard</h2>
        <p class="muted" style="margin-top:0;">A simple executive snapshot for the analyst queue.</p>
      </div>

      @if (errorMessage) {
        <div class="alert error">{{ errorMessage }}</div>
      }

      @if (summary$ | async; as summary) {
        <div class="grid dashboard-grid">
          <article class="card"><div class="muted">Total Transactions</div><div class="stat-number">{{ summary.totalTransactions }}</div></article>
          <article class="card"><div class="muted">Pending Reviews</div><div class="stat-number">{{ summary.pendingReviews }}</div></article>
          <article class="card"><div class="muted">High Risk</div><div class="stat-number">{{ summary.highRisk }}</div></article>
          <article class="card"><div class="muted">Escalated</div><div class="stat-number">{{ summary.escalated }}</div></article>
        </div>
      }

      <div class="card" style="display:flex;justify-content:space-between;align-items:center;gap:18px;flex-wrap:wrap;">
        <div>
          <h3 style="margin:0 0 8px;">Start analyst review</h3>
          <p class="muted" style="margin:0;">Open the transaction queue, filter suspicious records, and document your decision.</p>
        </div>
        <a class="btn" routerLink="/transactions">Open Review Queue</a>
      </div>
    </section>
  `
})
export class DashboardComponent {
  errorMessage = '';
  summary$: Observable<DashboardSummary | null> = this.transactionService.getDashboardSummary().pipe(
    catchError(error => {
      console.error('Failed to load dashboard summary', error);
      this.errorMessage = 'Failed to load dashboard summary. Please check that the API is running and try again.';
      return of(null);
    })
  );

  constructor(private readonly transactionService: TransactionService) {}
}

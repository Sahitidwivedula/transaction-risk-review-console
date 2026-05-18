import { CurrencyPipe, DatePipe, NgClass } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { ReviewActionType, Transaction } from '../../core/models/transaction.model';
import { TransactionService } from '../../core/services/transaction.service';

@Component({
  selector: 'app-transaction-detail',
  standalone: true,
  imports: [FormsModule, RouterLink, CurrencyPipe, DatePipe, NgClass],
  template: `
    @if (isLoading) {
      <section class="grid"><p class="muted">Loading transaction details...</p></section>
    } @else if (errorMessage) {
      <section class="grid">
        <a routerLink="/transactions" class="muted">← Back to queue</a>
        <div class="alert error">{{ errorMessage }}</div>
      </section>
    } @else if (transaction) {
      <section class="grid">
        <a routerLink="/transactions" class="muted">← Back to queue</a>
        <div class="grid detail-grid">
          <article class="card">
            <div class="actions" style="justify-content:space-between;">
              <div>
                <h2 style="margin:0 0 6px;">{{ transaction.transactionReference }}</h2>
                <p class="muted" style="margin:0;">{{ transaction.customerName }} · {{ transaction.accountNumberMasked }}</p>
              </div>
              <span class="badge" [ngClass]="transaction.status.toLowerCase()">{{ transaction.status }}</span>
            </div>

            <div style="margin-top:18px;">
              <div class="kv"><strong>Amount</strong><span>{{ transaction.amount | currency }}</span></div>
              <div class="kv"><strong>Merchant</strong><span>{{ transaction.merchant }}</span></div>
              <div class="kv"><strong>Country</strong><span>{{ transaction.country }}</span></div>
              <div class="kv"><strong>Transaction Date</strong><span>{{ transaction.transactionDate | date:'medium' }}</span></div>
              <div class="kv"><strong>Risk Level</strong><span><span class="badge" [ngClass]="transaction.riskLevel.toLowerCase()">{{ transaction.riskLevel }} · {{ transaction.riskScore }}</span></span></div>
            </div>

            <h3>Risk Flags</h3>
            @for (flag of transaction.riskFlags; track flag.id) {
              <div class="risk-flag">
                <strong>{{ flag.flagType }}</strong>
                <p style="margin:6px 0;">{{ flag.description }}</p>
                <span class="badge" [ngClass]="flag.severity.toLowerCase()">{{ flag.severity }}</span>
              </div>
            }

            <h3>Recent Customer Transaction History</h3>
            <div class="table-wrap">
              <table>
                <thead><tr><th>Merchant</th><th>Country</th><th>Amount</th><th>Date</th></tr></thead>
                <tbody>
                  @for (history of transaction.customerTransactionHistory; track history.id) {
                    <tr><td>{{ history.merchant }}</td><td>{{ history.country }}</td><td>{{ history.amount | currency }}</td><td>{{ history.transactionDate | date:'mediumDate' }}</td></tr>
                  }
                </tbody>
              </table>
            </div>
          </article>

          <aside class="card">
            <h3 style="margin-top:0;">Analyst Decision</h3>
            <textarea rows="5" style="width:100%;" placeholder="Enter analyst notes" [(ngModel)]="notes" maxlength="500"></textarea>
            <small class="muted">{{ notes.length }}/500 characters</small>
            @if (validationMessage) { <p class="alert error">{{ validationMessage }}</p> }
            <div class="actions" style="margin-top:12px;">
              <button class="btn" [disabled]="isSubmitting" (click)="submitDecision('approve')">Approve</button>
              <button class="btn warning" [disabled]="isSubmitting" (click)="submitDecision('escalate')">Escalate</button>
              <button class="btn danger" [disabled]="isSubmitting" (click)="submitDecision('reject')">Reject</button>
            </div>
            @if (message) { <p class="muted" style="font-weight:700;">{{ message }}</p> }

            <hr style="border:0;border-top:1px solid #edf1f5;margin:20px 0;" />
            <h3>AI Assistance</h3>
            <p class="muted">Generates a short risk explanation using the selected transaction details and risk flags.</p>
            <button class="btn secondary" (click)="generateAiSummary()" [disabled]="loadingAi">{{ loadingAi ? 'Generating...' : 'Generate AI Risk Summary' }}</button>
            @if (aiSummary) { <div class="ai-box">{{ aiSummary }}</div> }

            <h3>Audit History</h3>
            @for (action of transaction.reviewActions; track action.id) {
              <div class="risk-flag">
                <strong>{{ action.action }}</strong>
                <p style="margin:6px 0;">{{ action.notes }}</p>
                <small class="muted">{{ action.reviewedBy }} · {{ action.reviewedAt | date:'medium' }}</small>
              </div>
            } @empty {
              <p class="muted">No review actions yet.</p>
            }
          </aside>
        </div>
      </section>
    }
  `
})
export class TransactionDetailComponent implements OnInit, OnDestroy {
  transaction?: Transaction;
  notes = '';
  message = '';
  validationMessage = '';
  errorMessage = '';
  aiSummary = '';
  loadingAi = false;
  isLoading = false;
  isSubmitting = false;

  private readonly destroy$ = new Subject<void>();

  constructor(private readonly route: ActivatedRoute, private readonly transactionService: TransactionService) {}

  ngOnInit(): void { this.loadTransaction(); }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadTransaction(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading = true;
    this.errorMessage = '';

    this.transactionService.getTransaction(id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: tx => {
          this.transaction = tx;
          this.isLoading = false;
        },
        error: error => {
          console.error('Failed to load transaction', error);
          this.errorMessage = 'Failed to load transaction details. Please check that the API is running and try again.';
          this.isLoading = false;
        }
      });
  }

  submitDecision(action: ReviewActionType): void {
    if (!this.transaction) return;

    const cleanNotes = this.notes.trim();
    if (cleanNotes.length < 3) {
      this.validationMessage = 'Please enter analyst notes before submitting a decision.';
      return;
    }

    this.validationMessage = '';
    this.message = '';
    this.isSubmitting = true;

    const request = { notes: cleanNotes, reviewedBy: 'Demo Analyst' };

    this.transactionService.performReviewAction(this.transaction.id, action, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: updated => {
          this.transaction = updated;
          this.notes = '';
          this.message = `Transaction ${updated.status.toLowerCase()} successfully`;
          this.isSubmitting = false;
        },
        error: error => {
          console.error('Failed to submit review decision', error);
          this.validationMessage = 'Failed to submit decision. Please try again.';
          this.isSubmitting = false;
        }
      });
  }

  generateAiSummary(): void {
    if (!this.transaction) return;
    this.loadingAi = true;
    this.aiSummary = '';

    this.transactionService.generateAiRiskSummary(this.transaction.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: result => {
          this.aiSummary = result.summary;
          this.loadingAi = false;
        },
        error: error => {
          console.error('Failed to generate AI summary', error);
          this.aiSummary = 'Unable to generate AI summary. Please review the risk flags and customer history manually.';
          this.loadingAi = false;
        }
      });
  }
}

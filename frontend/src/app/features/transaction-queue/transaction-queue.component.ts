import { CurrencyPipe, DatePipe, NgClass } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { Transaction } from '../../core/models/transaction.model';
import { TransactionService } from '../../core/services/transaction.service';

@Component({
  selector: 'app-transaction-queue',
  standalone: true,
  imports: [FormsModule, RouterLink, CurrencyPipe, DatePipe, NgClass],
  template: `
    <section class="grid">
      <div>
        <h2 style="margin-bottom:6px;">Transaction Review Queue</h2>
        <p class="muted" style="margin-top:0;">Filter, investigate, and open suspicious transactions.</p>
      </div>

      <div class="card actions">
        <input class="input" style="min-width:280px;" placeholder="Search transactions" [(ngModel)]="search" (input)="loadTransactions()" />
        <select class="select" aria-label="Risk Level" [(ngModel)]="riskLevel" (change)="loadTransactions()">
          <option value="">All Risk Levels</option>
          <option value="High">High</option>
          <option value="Medium">Medium</option>
          <option value="Low">Low</option>
        </select>
        <select class="select" aria-label="Status" [(ngModel)]="status" (change)="loadTransactions()">
          <option value="">All Statuses</option>
          <option value="Pending">Pending</option>
          <option value="Approved">Approved</option>
          <option value="Escalated">Escalated</option>
          <option value="Rejected">Rejected</option>
        </select>
        <button class="btn secondary" (click)="resetFilters()">Reset</button>
      </div>

      @if (errorMessage) {
        <div class="alert error">{{ errorMessage }}</div>
      }

      <div class="card table-wrap">
        @if (isLoading) {
          <p class="muted">Loading transactions...</p>
        } @else {
          <table>
            <thead>
              <tr>
                <th>Reference</th>
                <th>Customer</th>
                <th>Amount</th>
                <th>Merchant</th>
                <th>Country</th>
                <th>Risk</th>
                <th>Status</th>
                <th>Date</th>
                <th class="actions-column">Action</th>
              </tr>
            </thead>
            <tbody>
              @for (tx of transactions; track tx.id) {
                <tr>
                  <td><strong>{{ tx.transactionReference }}</strong></td>
                  <td>{{ tx.customerName }}</td>
                  <td>{{ tx.amount | currency }}</td>
                  <td>{{ tx.merchant }}</td>
                  <td>{{ tx.country }}</td>
                  <td><span class="badge" [ngClass]="tx.riskLevel.toLowerCase()">{{ tx.riskLevel }} · {{ tx.riskScore }}</span></td>
                  <td><span class="badge" [ngClass]="tx.status.toLowerCase()">{{ tx.status }}</span></td>
                  <td>{{ tx.transactionDate | date:'mediumDate' }}</td>
                  <td class="actions-column">
                    <a class="btn secondary view-details-btn" [routerLink]="['/transactions', tx.id]">View Details</a>
                  </td>
                </tr>
              } @empty {
                <tr><td colspan="9" class="muted">No transactions found.</td></tr>
              }
            </tbody>
          </table>
        }
      </div>
    </section>
  `
})
export class TransactionQueueComponent implements OnInit, OnDestroy {
  transactions: Transaction[] = [];
  search = '';
  riskLevel = '';
  status = '';
  isLoading = false;
  errorMessage = '';

  private readonly destroy$ = new Subject<void>();

  constructor(private readonly transactionService: TransactionService) {}

  ngOnInit(): void { this.loadTransactions(); }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadTransactions(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.transactionService.getTransactions({ search: this.search, riskLevel: this.riskLevel, status: this.status })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: data => {
          this.transactions = data;
          this.isLoading = false;
        },
        error: error => {
          console.error('Failed to load transactions', error);
          this.errorMessage = 'Failed to load transactions. Please check that the API is running and try again.';
          this.isLoading = false;
        }
      });
  }

  resetFilters(): void {
    this.search = '';
    this.riskLevel = '';
    this.status = '';
    this.loadTransactions();
  }
}

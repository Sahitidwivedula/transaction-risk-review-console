import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AiRiskSummaryResponse, DashboardSummary, ReviewActionType, ReviewRequest, Transaction, TransactionQuery } from '../models/transaction.model';

@Injectable({ providedIn: 'root' })
export class TransactionService {
  private readonly apiUrl = environment.apiBaseUrl;

  constructor(private readonly http: HttpClient) {}

  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.apiUrl}/dashboard/summary`);
  }

  getTransactions(query: TransactionQuery = {}): Observable<Transaction[]> {
    let params = new HttpParams();
    if (query.search) params = params.set('search', query.search);
    if (query.riskLevel) params = params.set('riskLevel', query.riskLevel);
    if (query.status) params = params.set('status', query.status);
    return this.http.get<Transaction[]>(`${this.apiUrl}/transactions`, { params });
  }

  getTransaction(id: number): Observable<Transaction> {
    return this.http.get<Transaction>(`${this.apiUrl}/transactions/${id}`);
  }

  performReviewAction(id: number, action: ReviewActionType, request: ReviewRequest): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.apiUrl}/transactions/${id}/${action}`, request);
  }

  approveTransaction(id: number, request: ReviewRequest): Observable<Transaction> {
    return this.performReviewAction(id, 'approve', request);
  }

  escalateTransaction(id: number, request: ReviewRequest): Observable<Transaction> {
    return this.performReviewAction(id, 'escalate', request);
  }

  rejectTransaction(id: number, request: ReviewRequest): Observable<Transaction> {
    return this.performReviewAction(id, 'reject', request);
  }

  generateAiRiskSummary(id: number): Observable<AiRiskSummaryResponse> {
    return this.http.post<AiRiskSummaryResponse>(`${this.apiUrl}/transactions/${id}/ai-risk-summary`, {});
  }
}

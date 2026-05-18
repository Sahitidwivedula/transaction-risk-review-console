export type RiskLevel = 'Low' | 'Medium' | 'High';
export type ReviewStatus = 'Pending' | 'Approved' | 'Escalated' | 'Rejected';
export type ReviewActionType = 'approve' | 'escalate' | 'reject';

export interface RiskFlag {
  id: number;
  flagType: string;
  description: string;
  severity: RiskLevel;
}

export interface ReviewAction {
  id: number;
  action: ReviewStatus;
  notes: string;
  reviewedBy: string;
  reviewedAt: string;
}

export interface CustomerTransactionHistory {
  id: number;
  merchant: string;
  country: string;
  amount: number;
  transactionDate: string;
}

export interface Transaction {
  id: number;
  transactionReference: string;
  customerName: string;
  accountNumberMasked: string;
  amount: number;
  merchant: string;
  country: string;
  transactionDate: string;
  riskScore: number;
  riskLevel: RiskLevel;
  status: ReviewStatus;
  createdAt: string;
  riskFlags: RiskFlag[];
  reviewActions: ReviewAction[];
  customerTransactionHistory: CustomerTransactionHistory[];
}

export interface DashboardSummary {
  totalTransactions: number;
  pendingReviews: number;
  approved: number;
  escalated: number;
  highRisk: number;
}

export interface TransactionQuery {
  search?: string;
  riskLevel?: string;
  status?: string;
}

export interface ReviewRequest {
  notes: string;
  reviewedBy: string;
}

export interface AiRiskSummaryResponse {
  transactionId: number;
  summary: string;
}

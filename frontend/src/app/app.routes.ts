import { Routes } from '@angular/router';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { TransactionQueueComponent } from './features/transaction-queue/transaction-queue.component';
import { TransactionDetailComponent } from './features/transaction-detail/transaction-detail.component';

export const routes: Routes = [
  { path: '', component: DashboardComponent },
  { path: 'transactions', component: TransactionQueueComponent },
  { path: 'transactions/:id', component: TransactionDetailComponent },
  { path: '**', redirectTo: '' }
];

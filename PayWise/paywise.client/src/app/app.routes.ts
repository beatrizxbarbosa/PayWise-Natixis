import { Routes } from '@angular/router';
import { RegisterComponent } from './auth/components/register/register.component';
import { LoginComponent } from './auth/components/login/login.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { TransactionsComponent } from './pages/transactions/transactions.component';
import { WalletComponent } from './pages/wallet/wallet.component';
import { PaymentsComponent } from './pages/payments/payments.component';
import { AdminComponent } from './pages/admin/admin.component';
import { AdminGuard } from './admin.guard';
import { ProfileComponent } from './pages/profile/profile.component';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'register', component: RegisterComponent },
  { path: 'login', component: LoginComponent },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'transactions', component: TransactionsComponent },
  { path: 'wallet', component: WalletComponent },
  { path: 'payments', component: PaymentsComponent },
  { path: 'profile', component: ProfileComponent },
  { path: 'admin', component: AdminComponent, canActivate: [AdminGuard] },
  {
    path: 'admin/transactions',
    component: TransactionsComponent,
    canActivate: [AdminGuard],
  },
];

import { Component, OnInit, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { SelectionModel } from '@angular/cdk/collections';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { Router, RouterModule } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { HeaderComponent } from '../../shared/header/header.component';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { LanguageSwitcherComponent } from '../../shared/language-switcher/language-switcher.component';
import { TransactionService } from '../../services/transaction.service';
import { Transaction } from '../../models/transaction';
import Chart from 'chart.js/auto';
import ChartDataLabels from 'chartjs-plugin-datalabels';
import { TranslateModule } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { UserService } from '../../services/user.service';
import { UserProfile } from '../../models/userprofile';
import { BankService, UserBankDetailsDto } from '../../services/bank.service';
import { TransactionsTableComponent } from '../../shared/transactions-table/transactions-table.component';
import { WalletService } from '../../services/wallet.service';
import { Wallet } from '../../models/wallet';
import { AuthService } from '../../services/auth-service';

interface BankDisplay extends UserBankDetailsDto {
  icon: string;
}

const BANK_ICONS: { [key: string]: string } = {
  'CITIZENS NATIONAL BANK': 'account_balance',
  'Banco de Investimento Global SA, Sucursal en España': 'currency_exchange',
  'REGIONS BANK': 'credit_card',
  'Magyar Export-Import Bank Zártkörűen Működő Rt.': 'apartment',
  MoneyTree: 'savings',
  NatBank: 'home',
};

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatButtonModule,
    MatIconModule,
    HeaderComponent,
    SidebarComponent,
    MatCardModule,
    MatToolbarModule,
    MatTableModule,
    MatCheckboxModule,
    TranslateModule,
    LanguageSwitcherComponent,
    TransactionsTableComponent,
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
})
export class DashboardComponent implements OnInit, AfterViewInit {

  dataSource = new MatTableDataSource<Transaction>([]);
  selection = new SelectionModel<Transaction>(true, []);
  wallet?: Wallet;
  profile?: UserProfile;
  banks: BankDisplay[] = [];
  isBalanceHidden = false;
  isAdmin: boolean = false;

  transactionsDataSource = new MatTableDataSource<Transaction>([]);

  constructor(
    private transactionService: TransactionService,
    private walletService: WalletService,
    private userService: UserService,
    private translate: TranslateService,
    private bankService: BankService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.isAdmin = this.authService.isAdmin();
  
    if(this.isAdmin){
      this.router.navigate(['/admin']);
    }

    this.fetchWallet();
    this.fetchUser();
    this.fetchTransactions();
  }

  fetchWallet() {
    this.walletService.getMyWallet().subscribe({
      next: (data) => {
        this.wallet = data;
      },
      error: (err) => {
        console.error('Error fetching wallet:', err);
      },
    });
  }

  fetchUser() {
    this.userService.getUserProfile().subscribe({
      next: (data) => {
        this.profile = data;
        this.fetchBanks();
      },
      error: (err) => {
        console.error('Error fetching user profile:', err);
      },
    });
  }

  fetchTransactions() {
    this.transactionService.getTransactions().subscribe({
      next: (data) => {
        this.dataSource.data = data;
      },
      error: (err) => {
        console.error('Error fetching transactions:', err);
      },
    });
  }

  fetchBanks() {
    if (!this.profile) {
      console.error('No user profile loaded yet.');
      return;
    }

    const userId = this.profile.userId;
    this.bankService.getUserBankDetails(userId).subscribe({
      next: (data: UserBankDetailsDto[]) => {
        this.banks = data.map((bankDto) => ({
          ...bankDto,
          icon: BANK_ICONS[bankDto.bankName] || 'account_balance',
        }));
      },
      error: (err) => console.error('Error fetching banks:', err),
    });
  }

  toggleVisibility() {
    this.isBalanceHidden = !this.isBalanceHidden;

    const amount = document.querySelector('.balance-amount');

    this.isBalanceHidden && amount?.classList.add('balance-blurred');
    !this.isBalanceHidden && amount?.classList.remove('balance-blurred');
  }

  get isForbidden(): boolean {
    const token = localStorage.getItem('token');
    return !token;
  }

  isAllRowsSelected() {
    const numSelected = this.selection.selected.length;
    const numRows = this.dataSource.data.length;
    return numSelected === numRows;
  }

  toggleAllRows() {
    if (this.isAllRowsSelected()) {
      this.selection.clear();
    } else {
      this.selection.select(...this.dataSource.data);
    }
  }

  ngAfterViewInit(): void {
    Chart.register(ChartDataLabels);
    this.createExpensesPieChart();
  }

  createExpensesPieChart(): void {
    const ctx = document.getElementById(
      'expensesPieChart'
    ) as HTMLCanvasElement;

    const data = {
      labels: ['Withdrawals', 'Payments', 'Deposits', 'Transfers', 'Bills'],
      datasets: [
        {
          data: [50, 40, 30, 20, 15],
          backgroundColor: [
            '#8b90c9',
            '#1a67b5',
            '#848484',
            '#ffffff',
            '#4aa9d9',
          ],
          borderColor: '#314f79',
          borderWidth: 2,
        },
      ],
    };

    const options = {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: false,
        },
        tooltip: {
          callbacks: {
            label: function (context: any) {
              const label = context.label || '';
              const value = context.raw || 0;
              const total = context.chart.data.datasets[0].data.reduce(
                (sum: number, current: number) => sum + current,
                0
              );
              const percentage = ((value / total) * 100).toFixed(1) + '%';
              return `${label}: ${percentage}`;
            },
          },
        },
        datalabels: {
          color: '#283d5c',
          font: {
            weight: 'bold',
            size: 12,
          },
          formatter: (value: any, context: any) => {
            const total = context.chart.data.datasets[0].data.reduce(
              (sum: number, current: number) => sum + current,
              0
            );
            const percentage = ((value / total) * 100).toFixed(1) + '%';
            return percentage;
          },
          anchor: 'center',
          align: 'center',
          offset: 0,
          textAlign: 'center',
          borderRadius: 4,
          backgroundColor: (context: any) =>
            context.dataset.backgroundColor[context.dataIndex],
          padding: {
            top: 4,
            bottom: 4,
            left: 6,
            right: 6,
          },
        },
      },
      cutout: '60%',
    };

    new Chart(ctx, {
      type: 'doughnut',
      data: data,
      options: options as any,
    });
  }
}

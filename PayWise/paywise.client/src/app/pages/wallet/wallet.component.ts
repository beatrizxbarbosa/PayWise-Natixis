import { Component, OnInit, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { SelectionModel } from '@angular/cdk/collections';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { RouterModule } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { HeaderComponent } from '../../shared/header/header.component';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { LanguageSwitcherComponent } from '../../shared/language-switcher/language-switcher.component';
import { TransactionService } from '../../services/transaction.service';
import { Transaction } from '../../models/transaction';
import { TranslateModule } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { UserService } from '../../services/user.service';
import { UserProfile } from '../../models/userprofile';
import { WalletService } from '../../services/wallet.service';
import { Wallet } from '../../models/wallet';
import { BankService, UserBankDetailsDto } from '../../services/bank.service';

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
  ],
  templateUrl: './wallet.component.html',
  styleUrls: ['./wallet.component.scss'],
})
export class WalletComponent implements OnInit {
  displayedColumns: string[] = [
    'select',
    'transactionId',
    'transactionDate',
    'walletId',
    'amount',
    'transactionType',
  ];
  dataSource = new MatTableDataSource<Transaction>([]);
  selection = new SelectionModel<Transaction>(true, []);
  wallet?: Wallet;
  profile?: UserProfile;
  userBanks: UserBankDetailsDto[] = [];
  isBalanceHidden = false;

  transactionsDataSource = new MatTableDataSource<Transaction>([]);

  constructor(
    private transactionService: TransactionService,
    private walletService: WalletService,
    private userService: UserService,
    private translate: TranslateService,
    private bankService: BankService
  ) {}

  ngOnInit() {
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
        if (this.profile?.userId) {
          this.fetchUserBankDetails(this.profile.userId);
        }
      },
      error: (err) => {
        console.error('Error fetching user profile:', err);
      },
    });
  }

  fetchUserBankDetails(userId: number) {
    this.bankService.getUserBankDetails(userId).subscribe({
      next: (banks) => {
        this.userBanks = banks;
      },
      error: (err) => {
        console.error('Error fetching user bank details:', err);
      },
    });
  }

  fetchTransactions() {
    this.transactionService.getMyTransactions().subscribe({
      next: (data) => {
        this.dataSource.data = data;
      },
      error: (err) => {
        console.error('Error fetching transactions:', err);
      },
    });
  }

  toggleVisibility() {
    this.isBalanceHidden = !this.isBalanceHidden;

    const amounts = document.querySelectorAll('.amount');
    const tableBalances = document.querySelectorAll(
      '.table-row span:nth-child(3)'
    ); 
    const limitAmounts = document.querySelectorAll('.limit-amount span');

    amounts.forEach((amountElement) => {
      if (this.isBalanceHidden) {
        amountElement.classList.add('balance-blurred');
      } else {
        amountElement.classList.remove('balance-blurred');
      }
    });

    tableBalances.forEach((balanceElement) => {
      if (this.isBalanceHidden) {
        balanceElement.classList.add('balance-blurred');
      } else {
        balanceElement.classList.remove('balance-blurred');
      }
    });

    limitAmounts.forEach((limitElement) => {
      if (this.isBalanceHidden) {
        limitElement.classList.add('balance-blurred');
      } else {
        limitElement.classList.remove('balance-blurred');
      }
    });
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
}

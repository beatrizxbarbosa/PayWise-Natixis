import { SelectionModel } from '@angular/cdk/collections';
import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Transaction } from '../../models/transaction';
import { AuthService } from '../../services/auth-service';
import { TransactionService } from '../../services/transaction.service';
import { WalletService } from '../../services/wallet.service';

@Component({
  selector: 'app-transactions-table',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatCheckboxModule,
    TranslateModule,
    RouterModule,
  ],
  templateUrl: './transactions-table.component.html',
  styleUrls: ['./transactions-table.component.scss'],
})
export class TransactionsTableComponent implements OnInit {

  @Input() dataSource: MatTableDataSource<Transaction> =
    new MatTableDataSource<Transaction>();
  @Input() enableSelection: boolean = false;

  selection = new SelectionModel<Transaction>(true, []);
  displayedColumns: string[] = [];

  myWalletId?: number;

  constructor(
    private translate: TranslateService,
    private transactionService: TransactionService,
    private authService: AuthService,
    private walletService: WalletService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.displayedColumns = [
      'transactionId',
      'transactionDate',
      'senderWalletId',
      'recipientWalletId',
      'amount',
      'transactionType',
    ];

    if (this.router.url.includes('/admin/transactions')) {
      this.fetchTransactions(true);
    } else {
      this.fetchTransactions(false);
    }

    if (this.enableSelection) {
      this.displayedColumns.unshift('select');
    }

    this.walletService.getMyWallet()
      .subscribe({
        next: (wallet) => {
          this.myWalletId = wallet.walletId ?? undefined;
        },
        error: (err) => {
          console.error('Error fetching wallet:', err);
        },
      });
    }
  

  fetchTransactions(isAdmin: boolean) {
    if (isAdmin) {
      this.transactionService.getAllTransactions().subscribe({
        next: (data) => {
          this.dataSource.data = data;
        },
        error: (err) => {
          console.error('Error fetching Admin transactions:', err);
        },
      });
    } else {
      this.transactionService.getMyTransactions().subscribe({
        next: (data) => {
          this.dataSource.data = data;
        },
        error: (err) => {
          console.error('Error fetching transactions:', err);
        },
      });
    }
  }

  isAllRowsSelected() {
    const numSelected = this.selection.selected.length;
    const numRows = this.dataSource.data.length;
    return numSelected === numRows;
  }

  toggleAllRows() {
    if (this.isAllRowsSelected()) {
      this.selection.clear();
      return;
    }
    this.selection.select(...this.dataSource.data);
  }
}

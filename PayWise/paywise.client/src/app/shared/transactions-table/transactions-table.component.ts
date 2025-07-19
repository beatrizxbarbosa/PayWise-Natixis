import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { SelectionModel } from '@angular/cdk/collections';
import { TranslateModule } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { Transaction } from '../../models/transaction';
import { TransactionService } from '../../services/transaction.service';

@Component({
  selector: 'app-transactions-table',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatCheckboxModule, TranslateModule],
  templateUrl: './transactions-table.component.html',
  styleUrls: ['./transactions-table.component.scss'],
})
export class TransactionsTableComponent {
  @Input() dataSource: MatTableDataSource<Transaction> =
    new MatTableDataSource<Transaction>();
  @Input() enableSelection: boolean = false;

  selection = new SelectionModel<Transaction>(true, []);
  displayedColumns: string[] = [];

  constructor(
    private translate: TranslateService,
    private transactionService: TransactionService
  ) {}

  ngOnInit() {
    this.displayedColumns = this.enableSelection
      ? [
          'select',
          'transactionId',
          'transactionDate',
          'senderWalletId',
          'recipientWalletId',
          'amount',
          'transactionType',
        ]
      : [
          'transactionId',
          'transactionDate',
          'senderWalletId',
          'recipientWalletId',
          'amount',
          'transactionType',
        ];
    this.fetchTransactions();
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

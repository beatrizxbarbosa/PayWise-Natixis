import { Component, Input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { HeaderComponent } from '../../shared/header/header.component';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { TransactionsTableComponent } from '../../shared/transactions-table/transactions-table.component';
import { UserProfile } from '../../models/userprofile';
import { Transaction } from '../../models/transaction';
import { SelectionModel } from '@angular/cdk/collections';
import { MatTableDataSource } from '@angular/material/table';
import { MatToolbar, MatToolbarModule } from '@angular/material/toolbar';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-transactions',
  imports: [
    MatCardModule,
    SidebarComponent,
    HeaderComponent,
    TransactionsTableComponent,
    MatToolbarModule,
    TranslateModule
  ],
  templateUrl: './transactions.component.html',
  styleUrl: './transactions.component.scss'
})
export class TransactionsComponent {

  @Input() dataSource: MatTableDataSource<Transaction> =
    new MatTableDataSource<Transaction>();
  @Input() enableSelection: boolean = false;

}

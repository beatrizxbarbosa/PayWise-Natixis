import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { SelectionModel } from '@angular/cdk/collections';
import { TranslateModule } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { UserService } from '../../services/user.service';
import { User } from '../../auth/components/register/model/user';
import { MatIconModule } from '@angular/material/icon';
@Component({
  selector: 'users-table',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatCheckboxModule, TranslateModule, MatIconModule],
  templateUrl: './users-table.component.html',
  styleUrls: ['./users-table.component.scss'],
})
export class UsersTableComponent {
  @Input() dataSource: MatTableDataSource<User> =
    new MatTableDataSource<User>();
  @Input() enableSelection: boolean = false;

  selection = new SelectionModel<User>(true, []);
  displayedColumns: string[] = [];

  constructor(
    private translate: TranslateService,
    private usersService: UserService
  ) {}

  ngOnInit() {
    this.displayedColumns = [
      "userId",
      "userName",
      "email",
      "phone",
      "userRole",
      "userStatus",
      "firstName",
      "lastName",
      "dateOfBirth",
      "nif"
    ];

    if(this.enableSelection) {
      this.displayedColumns.unshift('select');
    }


    this.fetchUsers();
  }

  get userStatusMapping() {
    return {
      0: 'USERS.ACTIVE',
      1: 'USERS.INACTIVE',
      2: 'USERS.BLOCKED'
    };
  }

  fetchUsers() {
    this.usersService.getUsers().subscribe({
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

  blockUser(userId: string) {
    // Logic to block the user.
    // Example: this.userService.blockUser(userId).subscribe(...);
    console.log(`Blocking user with ID: ${userId}`);
  }
  
  toggleActiveStatus(userId: string, currentStatus: number) {
    // Logic to toggle the user's active/inactive status.
    const newStatus = currentStatus === 0 ? 1 : 0; // 0 for active, 1 for inactive
    // Example: this.userService.updateUserStatus(userId, newStatus).subscribe(...);
    console.log(`Toggling status for user ${userId} to ${newStatus}`);
  }
  
  switchUserRole(userId: string, currentRole: number) {
    // Logic to switch the user's role between admin and user.
    const newRole = currentRole === 0 ? 1 : 0; // 0 for admin, 1 for user
    // Example: this.userService.updateUserRole(userId, newRole).subscribe(...);
    console.log(`Switching role for user ${userId} to ${newRole}`);
  }
}

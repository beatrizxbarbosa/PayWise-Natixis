import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { SelectionModel } from '@angular/cdk/collections';
import { TranslateModule } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { UserService } from '../../services/user.service';
import { UpdateUserRequest } from '../../auth/components/register/model/user';
import { MatIconModule } from '@angular/material/icon';
import { UserProfile } from '../../models/userprofile';
import { MatIconButton } from '@angular/material/button';
import { MatTooltip, MatTooltipModule } from '@angular/material/tooltip';
import { UserRole } from '../../auth/components/register/enum/user-role.enum';
import { UserStatus } from '../../auth/components/register/enum/user-status.enum';
import { MatToolbarModule } from '@angular/material/toolbar';
@Component({
  selector: 'users-table',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule, 
    MatCheckboxModule, 
    TranslateModule, 
    MatIconModule, 
    MatIconButton,
    MatTooltipModule,
    MatToolbarModule
  ],
  templateUrl: './users-table.component.html',
  styleUrls: ['./users-table.component.scss'],
})
export class UsersTableComponent {
  @Input() dataSource: MatTableDataSource<UserProfile> =
    new MatTableDataSource<UserProfile>();
  @Input() enableSelection: boolean = false;

  @Input() showAdminActions: boolean = false;

  @Output() upgradeToAdmin = new EventEmitter<UserProfile>(); // <--- Emit UserProfile
  @Output() toggleUserStatus = new EventEmitter<UserProfile>(); // <--- Emit UserProfile
  @Output() blockUser = new EventEmitter<UserProfile>(); // <--- Emit UserProfile

  
  selection = new SelectionModel<UserProfile>(true, []);
  displayedColumns: string[] = [];

  constructor(
    private translate: TranslateService,
    private userService: UserService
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

    this.displayedColumns.push('actions');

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
    this.userService.getUsers().subscribe({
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
    } else {
      this.selection.select(...this.dataSource.data);
    }
  }

  getUserRoleString(roleNumber: number): string {
    return roleNumber === 0 ? 'Admin' : 'User';
  }

  onUpgradeToAdmin(user: UserProfile): void { 
    if (confirm(`Are you sure you want to upgrade ${user.userName} to Admin?`)) {

      this.userService.updateUserRole(user.userId, UserRole.Admin).subscribe({
        next: () => {
          console.log(`User ${user.userName} upgraded to admin.`);
          this.fetchUsers();
        },
        error: (err) => {
          console.error(`Error upgrading ${user.userName} to admin:`, err);
        },
      });
    }
  }

  onToggleUserStatus(user: UserProfile): void { 

    const newStatus = user.userStatus === UserStatus.Active ? UserStatus.Disabled : UserStatus.Active;

    if (confirm(`Are you sure you want to change ${user.userName}'s status to ${newStatus}?`)) {
      this.userService.updateUserStatus(user.userId, newStatus).subscribe({ // <--- Pass userId (number)
        next: () => {
          console.log(`User ${user.userName} status changed to ${newStatus}.`);
          this.fetchUsers();
        },
        error: (err) => {
          console.error(`Error changing ${user.userName}'s status:`, err);
        },
      });
    }
  }

  onBlockUser(user: UserProfile): void { 

    if (confirm(`Are you sure you want to block ${user.userName}? This action cannot be easily undone.`)) {
      this.userService.updateUserStatus(user.userId, UserStatus.Blocked).subscribe({ 
        next: () => {
          console.log(`User ${user.userName} blocked.`);
          this.fetchUsers();
        },
        error: (err) => {
          console.error(`Error blocking ${user.userName}:`, err);
        },
      });
    }
  }
  
}

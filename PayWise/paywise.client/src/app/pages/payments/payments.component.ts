import { CommonModule } from '@angular/common';
import { Component, Inject, inject, OnInit, ViewChild } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatInputModule } from '@angular/material/input';
import { MatTableDataSource } from '@angular/material/table';
import { MatStepperModule, MatStepper } from '@angular/material/stepper';
import { MatButtonModule } from '@angular/material/button';
import { MatRadioModule } from '@angular/material/radio';
import { Transaction } from '../../models/transaction';
import {
  PaymentPayload,
  RefundPayload,
  TransactionService,
  TransferPayload,
} from '../../services/transaction.service';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { HeaderComponent } from '../../shared/header/header.component';
import { LanguageSwitcherComponent } from '../../shared/language-switcher/language-switcher.component';
import { UserService } from '../../services/user.service';
import {
  MAT_DIALOG_DATA,
  MatDialog,
  MatDialogActions,
  MatDialogContent,
  MatDialogRef,
} from '@angular/material/dialog';
import { WalletService } from '../../services/wallet.service';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-payments',
  imports: [
    MatCardModule,
    MatInputModule,
    CommonModule,
    SidebarComponent,
    HeaderComponent,
    ReactiveFormsModule,
    MatStepperModule,
    MatButtonModule,
    MatRadioModule,
    LanguageSwitcherComponent,
    TranslateModule,
  ],
  templateUrl: './payments.component.html',
  styleUrl: './payments.component.scss',
})
export class PaymentsComponent implements OnInit {
  @ViewChild('stepper') stepper!: MatStepper;

  firstFormGroup: FormGroup;
  secondFormGroup: FormGroup;

  transferComplete: boolean = false;
  sendingTransfer: boolean = false;

  myWalletId: string = '';

  transactionsDataSource = new MatTableDataSource<Transaction>([]);
  recipientName: string = '';

  constructor(
    private fb: FormBuilder,
    private transactionService: TransactionService,
    private userService: UserService,
    private dialog: MatDialog,
    private walletService: WalletService
  ) {
    this.firstFormGroup = this.fb.group({
      transferType: ['', Validators.required],
    });

    this.secondFormGroup = this.fb.group({
      walletId: ['', Validators.required],
      amount: ['', [Validators.required, Validators.min(0.01)]],
      message: [''],
    });
  }

  ngOnInit(): void {
    this.fetchWallet();
  }

  fetchWallet() {
    this.walletService.getMyWallet().subscribe({
      next: (data) => {
        this.myWalletId = data.walletId ? `${data.walletId}` : 'Unknown';
      },
      error: (err) => {
        console.error('Error fetching wallet:', err);
      },
    });
  }

  openConfirmationDialog(): void {
    const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
      width: '300px',
      data: {
        title: 'Confirm Transfer',
        message: 'Are you sure you want to send this transfer?',
      },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.sendTransfer();
      } else {
        console.log('Transfer cancelled by user.');
      }
    });
  }

  sendTransfer(): void {
    if (this.firstFormGroup.invalid || this.secondFormGroup.invalid) {
      this.firstFormGroup.markAllAsTouched();
      this.secondFormGroup.markAllAsTouched();
      return;
    }

    this.sendingTransfer = true;
    this.transferComplete = false;

    let payload: TransferPayload | PaymentPayload | RefundPayload | undefined;

    if (this.firstFormGroup.value.transferType === 'another_wallet') {
      payload = {
        transactionType: 2,
        recipientWalletId: this.secondFormGroup.value.walletId,
        amount: this.secondFormGroup.value.amount,
        message: this.secondFormGroup.value.message,
      };
    } else if (this.firstFormGroup.value.transferType === 'bill_payment') {
      payload = {
        transactionType: 3,
        recipientWalletId: this.secondFormGroup.value.walletId,
        amount: this.secondFormGroup.value.amount,
        message: this.secondFormGroup.value.message,
      };
    } else if (this.firstFormGroup.value.transferType === 'refund') {
      payload = {
        transactionType: 4,
        recipientWalletId: this.secondFormGroup.value.walletId,
        amount: this.secondFormGroup.value.amount,
        message: this.secondFormGroup.value.message,
      };
    } else {
      console.error('Invalid transfer type selected');
      this.sendingTransfer = false;
      return;
    }

    this.transactionService.sendTransaction(payload).subscribe({
      next: (response) => {
        this.transferComplete = true;
        this.sendingTransfer = false;

        setTimeout(() => {
          this.transferComplete = false;
        }, 1500);

        this.firstFormGroup.reset({}, { emitEvent: false });
        this.firstFormGroup.markAsPristine();
        this.firstFormGroup.markAsUntouched();

        this.secondFormGroup.reset({}, { emitEvent: false });
        this.secondFormGroup.markAsPristine();
        this.secondFormGroup.markAsUntouched();

        this.stepper.reset();
      },
      error: (err) => {
        console.error('Transfer failed', err);
        this.sendingTransfer = false;
      },
    });
  }
}

@Component({
  selector: 'app-confirmation-dialog',
  template: `
    <h2 mat-dialog-title>{{ data.title }}</h2>
    <mat-dialog-content>
      <p>{{ data.message }}</p>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onConfirm()">
        OK
      </button>
    </mat-dialog-actions>
  `,
  styles: [
    `
      :host {
        display: block;
        background: linear-gradient(180deg, #314f79, #9e9eda);
        border-radius: 20px;
        box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1),
          0 2px 4px -1px rgba(0, 0, 0, 0.06);
        padding: 1.5rem;
        box-sizing: border-box;
      }
      *[mat-dialog-title] {
        color: rgb(255, 255, 255);
        font-size: 1.2rem;
        font-weight: 600;
        margin-bottom: 1rem;
      }
      mat-dialog-content {
        color: white;
        font-size: 0.95rem;
        line-height: 1.5;
        margin-bottom: 1.5rem;
      }
      mat-dialog-actions {
        padding-top: 1rem;
      }
      mat-dialog-actions button {
        padding: 0.75rem 1.5rem;
        font-size: 1rem;
        font-weight: 600;
        border-radius: 8px;
        transition: background-color 0.3s ease, transform 0.2s ease,
          box-shadow 0.3s ease;
      }
      mat-dialog-actions button.mat-raised-button.mat-primary {
        background-color: #4a90e2;
        color: white;
      }
      mat-dialog-actions button.mat-raised-button.mat-primary:hover {
        background-color: #357abd;
        transform: translateY(-2px);
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
      }
      mat-dialog-actions button.mat-button {
        color: #cbd5e1;
        background-color: transparent;
        border: 1px solid rgba(255, 255, 255, 0.3);
      }
      mat-dialog-actions button.mat-button:hover {
        background-color: rgba(255, 255, 255, 0.1);
      }
    `,
  ],
  imports: [MatDialogContent, MatDialogActions],
})
export class ConfirmationDialogComponent {
  constructor(
    public dialogRef: MatDialogRef<ConfirmationDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { title: string; message: string }
  ) {}

  onConfirm(): void {
    this.dialogRef.close(true);
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}

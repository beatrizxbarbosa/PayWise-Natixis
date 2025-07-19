import { CommonModule } from '@angular/common';
import { Component, OnInit, ViewChild } from '@angular/core';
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
import { TransactionService, TransferPayload } from '../../services/transaction.service';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { HeaderComponent } from '../../shared/header/header.component';
import { LanguageSwitcherComponent } from '../../shared/language-switcher/language-switcher.component';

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
        LanguageSwitcherComponent
    ],
    templateUrl: './payments.component.html',
    styleUrl: './payments.component.scss'
})
export class PaymentsComponent implements OnInit {
    @ViewChild('stepper') stepper!: MatStepper;

    firstFormGroup: FormGroup;
    secondFormGroup: FormGroup;

    transferComplete: boolean = false;
    sendingTransfer: boolean = false;

    myWalletId: string = 'USER-WALLET-XYZ-123';

    transactionsDataSource = new MatTableDataSource<Transaction>([]);
    recipientName: string = '';

    constructor(
        private fb: FormBuilder,
        private transactionService: TransactionService
    ) {
        this.firstFormGroup = this.fb.group({
            transferType: ['', Validators.required],
        });

        this.secondFormGroup = this.fb.group({
            walletId: ['', Validators.required],
            amount: ['', [Validators.required, Validators.min(0.01)]],
            message: ['']
        });
    }

    ngOnInit(): void {
    }

    sendTransfer(): void {
        if (this.firstFormGroup.invalid || this.secondFormGroup.invalid) {
            this.firstFormGroup.markAllAsTouched();
            this.secondFormGroup.markAllAsTouched();
            return;
        }

        this.sendingTransfer = true;
        this.transferComplete = false;

        const payload: TransferPayload = {
            recipient: this.secondFormGroup.value.walletId,
            walletId: this.secondFormGroup.value.walletId,
            amount: this.secondFormGroup.value.amount,
            message: this.secondFormGroup.value.message
        };

        this.transactionService.sendTransfer(payload).subscribe({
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

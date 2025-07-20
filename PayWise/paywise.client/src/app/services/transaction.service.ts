import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Transaction } from '../models/transaction';

export interface TransferPayload {
  transactionType: 2;
  recipientWalletId: string;
  amount: number;
  message?: string;
}

export interface PaymentPayload {
  transactionType: 3;
  recipientWalletId: string;
  amount: number;
  message?: string;
}

export interface RefundPayload {
  transactionType: 4;
  recipientWalletId: string;
  amount: number;
  message?: string;
}

@Injectable({
  providedIn: 'root',
})
export class TransactionService {
  private apiUrl = 'https://localhost:61311/api/Transaction';

  constructor(private http: HttpClient) {}

  getMyTransactions(): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(this.apiUrl + '/my');
  }

  getAllTransactions(): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(this.apiUrl + '/');
  }

  sendTransaction(
    payload: TransferPayload | PaymentPayload | RefundPayload
  ): Observable<any> {
    return this.http.post(this.apiUrl, payload);
  }
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Transaction } from '../models/transaction';

export interface TransferPayload {
  recipient: string;
  walletId: string;
  amount: number;
  message?: string;
}

@Injectable({
  providedIn: 'root',
})
export class TransactionService {
  private apiUrl = 'https://localhost:61311/api/Transaction';

  constructor(private http: HttpClient) {}

  getTransactions(): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(this.apiUrl + '/my');
  }

  sendTransfer(payload: TransferPayload): Observable<any> {
    return this.http.post(this.apiUrl, payload);
  }
}

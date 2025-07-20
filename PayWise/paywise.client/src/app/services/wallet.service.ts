import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Wallet } from '../models/wallet';

@Injectable({
  providedIn: 'root',
})
export class WalletService {
  private apiUrl = 'https://localhost:61311/api/Wallet';

  constructor(private http: HttpClient) {}

  getMyWallet(): Observable<Wallet> {
    return this.http.get<Wallet>(`${this.apiUrl}/my-wallet`);
  }
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface UserBankDetailsDto {
  bankId: number;
  bankName: string;
  isMainAccount: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class BankService {
  private apiUrl = 'https://localhost:61311/api/Bank';

  constructor(private http: HttpClient) {}

  getUserBankDetails(userId: number): Observable<UserBankDetailsDto[]> {
    return this.http.get<UserBankDetailsDto[]>(
      `${this.apiUrl}/user/${userId}/details`
    );
  }
}

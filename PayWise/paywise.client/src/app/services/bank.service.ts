import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Bank } from '../interfaces/bank.model';

@Injectable({
  providedIn: 'root'
})
export class BankService {
  // URL do seu endpoint no backend. Ajuste se for diferente.
  private apiUrl = '/api/Bank';

  constructor(private http: HttpClient) { }

  /**
   * Busca a lista de todos os bancos na API.
   * @returns Um Observable com um array de Banks.
   */
  public getBanks(): Observable<Bank[]> {
    return this.http.get<Bank[]>(this.apiUrl);
  }
}
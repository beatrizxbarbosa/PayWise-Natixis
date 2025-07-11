import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Bank } from './interfaces/bank.model';
import { BankService } from './services/bank.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  standalone: true,
  imports: [CommonModule]
})
export class AppComponent implements OnInit {

  public banks: Bank[] = [];
  public isLoading = true;
  public error: string | null = null;

  // Remova o 'private http: HttpClient' se não o for usar mais aqui
  constructor(private bankService: BankService) {}

  ngOnInit(): void {
    // Chame apenas o método que interessa
    this.loadBanks();
  }

  loadBanks(): void {
    this.isLoading = true;
    this.error = null;

    this.bankService.getBanks().subscribe({
      next: (data) => {
        this.banks = data;
        this.isLoading = false;
      },
      error: (err) => {
        // O objeto 'err' tem toda a informação que precisamos!
        console.error('Ocorreu um erro:', err); 
        this.error = 'Não foi possível carregar os dados.';
        this.isLoading = false;
      }
    });
  }

  title = 'paywise.client';
}
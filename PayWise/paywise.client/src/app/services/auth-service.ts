import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { LoginRequestDto } from '../auth/components/dto/login-request.dto';
import { LoginResponseDto } from '../auth/components/dto/login-response.dto';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private jwtToken: string | null = null;

  private apiUrl = 'https://localhost:61311/api/Auth';

  constructor(private http: HttpClient) {
    this.jwtToken = localStorage.getItem('token');
  }

  login(loginData: LoginRequestDto): Observable<LoginResponseDto> {
    return this.http.post<LoginResponseDto>(`${this.apiUrl}/login`, loginData);
  }

  getToken(): string | null {
    return this.jwtToken;
  }

  saveToken(token: string) {
    this.jwtToken = token;
    localStorage.setItem('token', token);
  }

  logout() {
    this.jwtToken = null;
    localStorage.removeItem('token');
  }
}

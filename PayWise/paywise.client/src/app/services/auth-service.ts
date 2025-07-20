import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { LoginRequestDto } from '../auth/components/dto/login-request.dto';
import { LoginResponseDto } from '../auth/components/dto/login-response.dto';
import { jwtDecode } from 'jwt-decode';

interface DecodedToken {
  aud: string;
  exp: string;
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role':
    | 'User'
    | 'Admin';
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name': string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier': string;
  iss: string;
}

interface User {
  userId: number;
  userName: string;
  email: string;
  phone: string | null;
  passwordHash: string;
  notifications: [];
  userRole: 1 | 0;
  userStatus: 1 | 0;
  userBanks: [];
  wallets: [];
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  nif: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private jwtToken: string | null = null;

  private apiUrl = 'https://localhost:61311/api/Auth';

  constructor(private http: HttpClient) {
    this.jwtToken = localStorage.getItem('token');
  }

  ngOnInit() {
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

  private decodeToken(): DecodedToken | undefined {
    const token = this.getToken();
    if (token) {
      try {
        return jwtDecode<DecodedToken>(token);
      } catch (error) {
        console.error('Error decoding JWT token:', error);
        return undefined;
      }
    }
    return undefined;
  }

  isAdmin(): boolean {
    const decodedToken: DecodedToken | undefined = this.decodeToken();

    const roleKey: string | undefined = Object.keys(decodedToken ?? {}).find(
      (key) => key.endsWith('identity/claims/role')
    );

    if (decodedToken && roleKey) {
      return decodedToken[roleKey as keyof DecodedToken] === 'Admin';
    }

    return false;
  }
}

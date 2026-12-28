import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environments';
import { ApiResponse } from '../models/ApiResponse';
import { LoginRequest } from '../models/LoginRequest';
import { LoginResponse } from '../models/response/LoginResponse';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly api = environment.apiUrl;
  private readonly tokenKey = 'galeria.auth.token';

  login(model: LoginRequest): Observable<ApiResponse<LoginResponse>> {
    return this.http
      .post<ApiResponse<LoginResponse>>(`${this.api}/Login`, model, { withCredentials: true })
      .pipe(tap((response) => response.success && this.salvarToken(response.data.token)));
  }

  obterToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  estaAutenticado(): boolean {
    return !!this.obterToken();
  }

  limparSessao(): void {
    localStorage.removeItem(this.tokenKey);
  }

  private salvarToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
  }
}

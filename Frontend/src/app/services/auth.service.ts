import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { LoginRequest, LoginResponse } from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly tokenKey = 'northstar_admin_token';
  private readonly expiryKey = 'northstar_admin_expiry';
  private readonly adminState = new BehaviorSubject<boolean>(this.hasValidSession());
  readonly isAdmin$ = this.adminState.asObservable();

  constructor(private readonly http: HttpClient) {
    window.addEventListener('northstar-auth-expired', () => this.logout());
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${environment.apiUrl}/auth/login`, credentials).pipe(
      tap(response => {
        localStorage.setItem(this.tokenKey, response.accessToken);
        localStorage.setItem(this.expiryKey, response.expiresAtUtc);
        this.adminState.next(true);
      })
    );
  }

  token(): string | null { return this.hasValidSession() ? localStorage.getItem(this.tokenKey) : null; }
  isAdmin(): boolean {
    const active = this.hasValidSession();
    if (!active && this.adminState.value) this.adminState.next(false);
    return active;
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.expiryKey);
    this.adminState.next(false);
  }

  private hasValidSession(): boolean {
    if (typeof localStorage === 'undefined') return false;
    const token = localStorage.getItem(this.tokenKey);
    const expiresAt = localStorage.getItem(this.expiryKey);
    return Boolean(token && expiresAt && Date.parse(expiresAt) > Date.now());
  }
}

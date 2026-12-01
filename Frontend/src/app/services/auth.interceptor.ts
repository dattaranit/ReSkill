import { Injectable } from '@angular/core';
import {
  HttpEvent, HttpHandler, HttpInterceptor, HttpRequest
} from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private readonly tokenKey = 'northstar_admin_token';
  private readonly expiryKey = 'northstar_admin_expiry';

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    const isLogin = request.url.endsWith('/auth/login');
    const isWrite = request.method !== 'GET' && request.method !== 'HEAD';
    const token = isWrite && !isLogin ? localStorage.getItem(this.tokenKey) : null;
    const outgoing = token
      ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : request;

    return next.handle(outgoing).pipe(catchError(error => {
      if (error.status === 401 && token) {
        localStorage.removeItem(this.tokenKey);
        localStorage.removeItem(this.expiryKey);
        window.dispatchEvent(new Event('northstar-auth-expired'));
      }
      return throwError(() => error);
    }));
  }
}

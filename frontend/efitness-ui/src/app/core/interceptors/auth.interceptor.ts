import { Injectable } from '@angular/core';
import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
} from '@angular/common/http';
import { Observable, BehaviorSubject, throwError } from 'rxjs';
import { catchError, filter, switchMap, take, finalize } from 'rxjs/operators';
import { Router } from '@angular/router';

import { AuthService } from '../services/auth/auth-service';

function isAuthUrl(url: string): boolean {
  return (
    url.includes('/auth/login') ||
    url.includes('/auth/register') ||
    url.includes('/auth/refresh')
  );
}

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private isRefreshing = false;
  private refreshSubject = new BehaviorSubject<string | null>(null);

  constructor(private authService: AuthService, private router: Router) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const accessToken = this.authService.getAccessToken();

    let authReq = req;
    if (accessToken && !isAuthUrl(req.url)) {
      authReq = req.clone({
        setHeaders: { Authorization: `Bearer ${accessToken}` },
      });
    }

    return next.handle(authReq).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status !== 401) return throwError(() => error);

        if (isAuthUrl(authReq.url)) {
          this.doLogout();
          return throwError(() => error);
        }

        const refreshToken = this.authService.getRefreshToken();
        if (!refreshToken) {
          this.doLogout();
          return throwError(() => error);
        }

        if (this.isRefreshing) {
          return this.refreshSubject.pipe(
            filter((t) => !!t),
            take(1),
            switchMap((t) => {
              const retryReq = authReq.clone({
                setHeaders: { Authorization: `Bearer ${t}` },
              });
              return next.handle(retryReq);
            })
          );
        }

        this.isRefreshing = true;
        this.refreshSubject.next(null);

        return this.authService.refreshTokens().pipe(
          switchMap((res) => {
            this.refreshSubject.next(res.accessToken);

            const retryReq = authReq.clone({
              setHeaders: { Authorization: `Bearer ${res.accessToken}` },
            });

            return next.handle(retryReq);
          }),
          catchError((refreshError) => {
            this.doLogout();
            return throwError(() => refreshError);
          }),
          finalize(() => {
            this.isRefreshing = false;
          })
        );
      })
    );
  }

  private doLogout(): void {
    this.authService.logout();
    this.router.navigate(['/auth/login']);
  }
}

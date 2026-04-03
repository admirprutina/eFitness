import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { tap } from 'rxjs/operators';

import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import {
  LoginRequest,
  RegisterRequest,
  LoginResponse,
} from '../../../api-services/auth/auth-api.model';

type RoleKey = 'admin' | 'trainer' | 'member';

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private api: AuthApiService) {}

  login(data: LoginRequest): Observable<LoginResponse> {
    return this.api.login(data).pipe(tap((res) => this.setTokens(res)));
  }

  register(data: RegisterRequest): Observable<LoginResponse> {
    return this.api.register(data).pipe(tap((res) => this.setTokens(res)));
  }

  refreshTokens(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      return throwError(() => new Error('No refresh token available.'));
    }

    return this.api.refresh(refreshToken).pipe(tap((res) => this.setTokens(res)));
  }

  setTokens(res: LoginResponse): void {
    localStorage.setItem('accessToken', res.accessToken);
    localStorage.setItem('refreshToken', res.refreshToken);

    if ((res as any).user) {
      localStorage.setItem('userInfo', JSON.stringify((res as any).user));
    }
  }

  getAccessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

  getRefreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }

  getUserInfo(): any | null {
    const raw = localStorage.getItem('userInfo');
    if (!raw) return null;
    try {
      return JSON.parse(raw);
    } catch {
      return null;
    }
  }

  logout(): void {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('userInfo');
  }

  getRoleKey(): RoleKey {
    const role = (this.getRoleFromToken() ?? this.getUserInfo()?.role ?? '').toLowerCase();
    if (role.includes('admin')) return 'admin';
    if (role.includes('trainer')) return 'trainer';
    return 'member';
  }

  getRoleFromToken(): string | null {
    const token = this.getAccessToken();
    if (!token) return null;

    const payload = this.decodeJwtPayload(token);
    if (!payload) return null;

    const role =
      payload['role'] ??
      payload['Role'] ??
      payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'];

    if (!role) return null;

    return Array.isArray(role) ? role[0] : String(role);
  }

  getUserIdFromToken(): number | null {
    const token = this.getAccessToken();
    if (!token) return null;

    try {
      const payloadPart = token.split('.')[1];
      const payloadJson = atob(payloadPart.replace(/-/g, '+').replace(/_/g, '/'));
      const payload = JSON.parse(payloadJson);

      const raw =
        payload.userId ||
        payload.sub ||
        payload.nameid ||
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];

      const id = Number(raw);
      return Number.isFinite(id) ? id : null;
    } catch {
      return null;
    }
  }

  getMemberId(): number | null {
    return this.getUserInfo()?.memberId ?? null;
  }

  getTrainerId(): number | null {
    return this.getUserInfo()?.trainerId ?? null;
  }

  getAdminId(): number | null {
    return this.getUserInfo()?.adminId ?? null;
  }

  getFullName(): string {
    const user = this.getUserInfo();

    const firstName = user?.firstName ?? user?.FirstName ?? '';
    const lastName = user?.lastName ?? user?.LastName ?? '';
    const fullName = `${firstName} ${lastName}`.trim();

    if (fullName) return fullName;

    const token = this.getAccessToken();
    if (token) {
      const payload = this.decodeJwtPayload(token);

      const tokenFirstName =
        payload?.given_name ??
        payload?.GivenName ??
        payload?.firstName ??
        payload?.FirstName ??
        payload?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname'] ??
        '';

      const tokenLastName =
        payload?.family_name ??
        payload?.FamilyName ??
        payload?.lastName ??
        payload?.LastName ??
        payload?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname'] ??
        '';

      const tokenFullName = `${tokenFirstName} ${tokenLastName}`.trim();
      if (tokenFullName) return tokenFullName;

      const name =
        payload?.name ??
        payload?.Name ??
        payload?.unique_name ??
        payload?.UniqueName ??
        payload?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'];

      if (name) return String(name);
    }

    return 'User';
  }

  private decodeJwtPayload(token: string): any | null {
    try {
      const base64Url = token.split('.')[1];
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      const jsonPayload = decodeURIComponent(
        atob(base64)
          .split('')
          .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
          .join('')
      );

      return JSON.parse(jsonPayload);
    } catch {
      return null;
    }
  }
}
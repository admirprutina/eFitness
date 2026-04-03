import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, map, Observable, Subject, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  GetMyNotificationsParams,
  NotificationListItemDto,
  PageResult,
} from './notification-api.models';

@Injectable({ providedIn: 'root' })
export class NotificationsApiService {
  private readonly baseUrl = `${environment.authApiUrl}/notifications`;

  private readonly unreadCountSubject = new BehaviorSubject<number>(0);
  readonly unreadCount$ = this.unreadCountSubject.asObservable();

  private readonly notificationsRefreshSubject = new Subject<void>();
  readonly notificationsRefresh$ = this.notificationsRefreshSubject.asObservable();

  constructor(private http: HttpClient) {}

  getMy(
    params: GetMyNotificationsParams = {}
  ): Observable<PageResult<NotificationListItemDto[]>> {
    let httpParams = new HttpParams();

    if (params.filter) {
      httpParams = httpParams.set('filter', params.filter);
    }

    if (params.page != null) {
      httpParams = httpParams.set('paging.page', params.page);
    }

    if (params.pageSize != null) {
      httpParams = httpParams.set('paging.pageSize', params.pageSize);
    }

    return this.http.get<PageResult<NotificationListItemDto[]>>(
      `${this.baseUrl}/my`,
      { params: httpParams }
    );
  }

  getLatestNotification(
    filter: 'all' | 'unread' = 'all'
  ): Observable<NotificationListItemDto | null> {
    return this.getMy({
      filter,
      page: 1,
      pageSize: 1,
    }).pipe(map((res) => res?.items?.[0] ?? null));
  }

  getUnreadCount(): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}/unread-count`);
  }

  loadUnreadCount(): Observable<number> {
    return this.getUnreadCount().pipe(
      tap((count) => this.unreadCountSubject.next(count))
    );
  }

  triggerRefresh(): void {
    this.notificationsRefreshSubject.next();
  }

  setUnreadCount(count: number): void {
    this.unreadCountSubject.next(count);
  }

  incrementUnreadCount(): void {
    const current = this.unreadCountSubject.value;
    this.unreadCountSubject.next(current + 1);
  }

  decrementUnreadCount(): void {
    const current = this.unreadCountSubject.value;
    this.unreadCountSubject.next(Math.max(0, current - 1));
  }

  markAsRead(notificationId: number): Observable<void> {
    return this.http.patch<void>(
      `${this.baseUrl}/${notificationId}/read`,
      {}
    );
  }

  markAllAsRead(): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/read-all`, {});
  }

  deleteSelected(notificationIds: number[]) {
    return this.http.delete<void>(`${this.baseUrl}`, {
      body: { notificationIds },
    });
  }

  deleteAll() {
    return this.http.delete<void>(`${this.baseUrl}/all`);
  }
}
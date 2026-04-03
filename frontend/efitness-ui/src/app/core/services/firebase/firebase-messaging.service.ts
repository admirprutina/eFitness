import { Injectable, NgZone } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Messaging, getToken, onMessage } from '@angular/fire/messaging';
import { Subject } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { NotificationsApiService } from '../../../api-services/notifications/notification-api.service';
import { ToastService } from '../ui/toast.service';
import { AuthService } from '../../../core/services/auth/auth-service';

export interface ForegroundPushMessage {
  title: string;
  body: string;
}

@Injectable({ providedIn: 'root' })
export class FirebaseMessagingService {
  private readonly _foregroundMessages$ = new Subject<ForegroundPushMessage>();
  public readonly foregroundMessages$ = this._foregroundMessages$.asObservable();

  private readonly _notificationsRefresh$ = new Subject<void>();
  public readonly notificationsRefresh$ = this._notificationsRefresh$.asObservable();

  constructor(
    private messaging: Messaging,
    private http: HttpClient,
    private notificationsApi: NotificationsApiService,
    private toastService: ToastService,
    private ngZone: NgZone,
    private auth: AuthService
  ) {}

  async requestPermission(): Promise<void> {
    try {
      const permission = await Notification.requestPermission();

      if (permission !== 'granted') {
        console.warn('[Firebase] Notification permission not granted.');
        return;
      }

      const token = await getToken(this.messaging, {
        vapidKey: environment.vapidKey,
        serviceWorkerRegistration: await navigator.serviceWorker.register(
          '/firebase-messaging-sw.js'
        ),
      });

      if (!token) {
        console.warn('[Firebase] No registration token received.');
        return;
      }

      console.log('[Firebase] FCM token:', token);

      await this.http
        .post<void>(`${environment.authApiUrl}/notifications/register-device-token`, {
          token,
        })
        .toPromise();

      console.log('[Firebase] Device token registered successfully.');
    } catch (error) {
      console.error('[Firebase] Error while requesting permission/token.', error);
    }
  }

  listen(): void {
  onMessage(this.messaging, (payload) => {
    this.ngZone.run(() => {
      console.log('[Firebase] Foreground message received:', payload);
      console.log('[Firebase] Foreground message data:', payload.data);

      const data = payload.data ?? {};

      const title = String(
        data['title'] ?? payload.notification?.title ?? 'Nova notifikacija'
      );

      const body = String(
        data['body'] ?? payload.notification?.body ?? ''
      );

      const type = String(
        data['type'] ?? data['notificationType'] ?? ''
      ).toLowerCase();

      const targetRole = String(
        data['targetRole'] ?? data['role'] ?? ''
      ).toLowerCase();

      const currentRole = (this.auth.getRoleFromToken() ?? '').toLowerCase();

      const text = `${title} ${body}`.toLowerCase();

      const isChatMessage =
        type === 'chat' ||
        type === 'message' ||
        type === 'chatmessage' ||
        type === 'chat-message' ||
        text.includes('nova poruka') ||
        text.includes('new message') ||
        text.includes('chat message');

      if (isChatMessage) {
        console.log('[Firebase] Toast skipped for chat message.');
        return;
      }

      if (targetRole && currentRole && targetRole !== currentRole) {
        console.log('[Firebase] Toast skipped because role does not match current user.');
        return;
      }

      this._foregroundMessages$.next({ title, body });
      this.toastService.show(title, body, 'info');
      this.notificationsApi.triggerRefresh();

      this.notificationsApi.loadUnreadCount().subscribe({
        next: (count) => {
          console.log('[Firebase] Unread count refreshed:', count);
        },
        error: (err) => {
          console.error('[Firebase] Failed to refresh unread count.', err);
        },
      });
    });
  });
}
}
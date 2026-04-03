import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AuthService } from '../../../core/services/auth/auth-service';

import {
  ConversationClearedEvent,
  RealtimeChatMessage,
  TypingEvent,
} from './chat-realtime.models';

@Injectable({ providedIn: 'root' })
export class ChatRealtimeService {
  private hub?: HubConnection;
  private lastToken: string | null = null;

  private readonly _messages$ = new Subject<RealtimeChatMessage>();
  public readonly messages$ = this._messages$.asObservable();

  private readonly _reconnected$ = new Subject<void>();
  public readonly reconnected$ = this._reconnected$.asObservable();

  private readonly _conversationCleared$ = new Subject<ConversationClearedEvent>();
  public readonly conversationCleared$ = this._conversationCleared$.asObservable();

  private readonly _typing$ = new Subject<TypingEvent>();
  public readonly typing$ = this._typing$.asObservable();

  constructor(private auth: AuthService) {}

  isConnected(): boolean {
    return this.hub?.state === HubConnectionState.Connected;
  }

  async connect(): Promise<void> {
    const token = this.auth.getAccessToken();

    if (!token) {
      await this.disconnect();
      this.lastToken = null;
      return;
    }

    if (this.lastToken && this.lastToken !== token) {
      await this.disconnect();
    }
    this.lastToken = token;

    if (
      this.hub?.state === HubConnectionState.Connected ||
      this.hub?.state === HubConnectionState.Connecting
    ) {
      return;
    }

    this.hub = new HubConnectionBuilder()
      .withUrl(environment.hubUrl, {
        accessTokenFactory: () => this.auth.getAccessToken() ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Information)
      .build();

    this.hub.on('ReceiveMessage', (payload: RealtimeChatMessage) => {
      this._messages$.next(payload);
    });

    this.hub.on('ConversationCleared', (payload: ConversationClearedEvent) => {
      this._conversationCleared$.next(payload);
    });

    this.hub.on('ReceiveTyping', (payload: TypingEvent) => {
      this._typing$.next(payload);
    });

    this.hub.onreconnected(async () => {
      try {
        await this.hub?.invoke('JoinChat');
      } finally {
        this._reconnected$.next();
      }
    });

    await this.hub.start();
    await this.hub.invoke('JoinChat');
  }

  async disconnect(): Promise<void> {
    if (!this.hub) return;

    try {
      await this.hub.stop();
    } catch {
      // ignore
    } finally {
      this.hub = undefined;
    }
  }

  async sendMessage(receiverUserId: number, message: string): Promise<void> {
    await this.connect();

    if (!this.hub || this.hub.state !== HubConnectionState.Connected) {
      throw new Error('Chat hub is not connected.');
    }

    await this.hub.invoke('SendMessage', receiverUserId, message);
  }

  async sendTyping(receiverUserId: number): Promise<void> {
    await this.connect();

    if (!this.hub || this.hub.state !== HubConnectionState.Connected) return;

    await this.hub.invoke('SendTyping', receiverUserId);
  }

  emitLocalClear(memberId: number, trainerId: number): void {
    const currentUserId = this.auth.getUserIdFromToken();
    if (!currentUserId) return;

    this._conversationCleared$.next({
      memberId,
      trainerId,
      clearedByUserId: currentUserId,
    });
  }
}

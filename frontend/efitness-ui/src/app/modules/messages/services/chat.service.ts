import { Injectable } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

import { ChatApiService } from '../../../api-services/messages/chat-api.service';
import {
  ConversationDto,
  HistoryMessageDto,
  ClearConversationRequest,
} from '../../../api-services/messages/chat-api.models';

import { ChatRealtimeService } from './chat-realtime.service';
import { RealtimeChatMessage, ConversationClearedEvent } from './chat-realtime.models';

@Injectable({ providedIn: 'root' })
export class ChatService {
  private readonly _conversations$ = new BehaviorSubject<ConversationDto[]>([]);
  public readonly conversations$ = this._conversations$.asObservable();

  private readonly _history$ = new BehaviorSubject<HistoryMessageDto[]>([]);
  public readonly history$ = this._history$.asObservable();

  private selectedMemberId: number | null = null;
  private selectedTrainerId: number | null = null;
  private subs: Subscription[] = [];

  constructor(
    private api: ChatApiService,
    private realtime: ChatRealtimeService
  ) {
    this.subs.push(
      this.realtime.messages$.subscribe((m) => this.onRealtimeMessage(m)),
      this.realtime.conversationCleared$.subscribe((e) => this.onConversationCleared(e))
    );
  }

  loadConversations(): void {
    this.api.getConversations().subscribe({
      next: (list) => this._conversations$.next(list),
      error: () => this._conversations$.next([]),
    });
  }

  selectConversation(memberId: number, trainerId: number): void {
    this.selectedMemberId = memberId;
    this.selectedTrainerId = trainerId;

    this.api.getHistory(memberId, trainerId).subscribe({
      next: (msgs) => this._history$.next(msgs),
      error: () => this._history$.next([]),
    });

    const payload: ClearConversationRequest = { memberId, trainerId };
    this.api.markAsRead(payload).subscribe({
      next: () => this.loadConversations(),
      error: () => {},
    });
  }

  async sendMessage(receiverUserId: number, text: string): Promise<void> {
    await this.realtime.sendMessage(receiverUserId, text);
  }

  async sendTyping(receiverUserId: number): Promise<void> {
    await this.realtime.sendTyping(receiverUserId);
  }

  clearSelectedConversation(): void {
    if (this.selectedMemberId == null || this.selectedTrainerId == null) return;

    const payload: ClearConversationRequest = {
      memberId: this.selectedMemberId,
      trainerId: this.selectedTrainerId,
    };

    this.api.clearConversation(payload).subscribe({
      next: () => {
        this._history$.next([]);
        this.loadConversations();
        this.realtime.emitLocalClear(payload.memberId, payload.trainerId);
      },
      error: () => {},
    });
  }

  private onRealtimeMessage(msg: RealtimeChatMessage): void {
    if (
      this.selectedMemberId === msg.memberId &&
      this.selectedTrainerId === msg.trainerId
    ) {
      const current = this._history$.value;

      const mapped: HistoryMessageDto = {
        messageId: msg.messageId,
        memberId: msg.memberId,
        trainerId: msg.trainerId,
        content: msg.text,
        sentAt: msg.sentAt,
        isFromMember: msg.isFromMember,
        isRead: true,
      };

      this._history$.next([...current, mapped]);
    }

    this.loadConversations();
  }

  private onConversationCleared(e: ConversationClearedEvent): void {
    if (this.selectedMemberId === e.memberId && this.selectedTrainerId === e.trainerId) {
      this._history$.next([]);
      this.loadConversations();
    }
  }
}

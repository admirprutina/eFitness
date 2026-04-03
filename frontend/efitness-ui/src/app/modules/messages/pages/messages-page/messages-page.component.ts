import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { Subscription } from 'rxjs';

import { AuthService } from '../../../../core/services/auth/auth-service';
import { ChatApiService } from '../../../../api-services/messages/chat-api.service';
import {
  ConversationDto,
  HistoryMessageDto,
  ContactDto,
} from '../../../../api-services/messages/chat-api.models';

import { ChatRealtimeService } from '../../services/chat-realtime.service';

type SelectedChat = {
  memberId: number;
  trainerId: number;
  peerUserId?: number;
  peerFullName?: string;
  peerRole?: string;
  source: 'conversation' | 'contact';
};

@Component({
  selector: 'app-messages-page',
  standalone: false,
  templateUrl: './messages-page.component.html',
  styleUrl: './messages-page.component.css',
})
export class MessagesPageComponent implements OnInit, OnDestroy {

  private auth = inject(AuthService);
  private chatApi = inject(ChatApiService);
  private chatRt = inject(ChatRealtimeService);

  role: 'member' | 'trainer' = 'trainer';

  listTab: 'conversations' | 'contacts' = 'conversations';

  contacts: ContactDto[] = [];
  conversations: ConversationDto[] = [];

  selected: ConversationDto | null = null;
  selectedChat: SelectedChat | null = null;

  history: HistoryMessageDto[] = [];

  loadingContacts = false;
  loadingConversations = false;
  loadingHistory = false;

  private historyKey: string | null = null;
  private subs: Subscription[] = [];

  ngOnInit(): void {
    this.role = this.auth.getRoleKey() === 'trainer' ? 'trainer' : 'member';

    this.loadConversations();
    this.loadContacts();

    this.chatRt.connect();

    this.subs.push(
      this.chatRt.messages$.subscribe((msg) => {
        const mapped: HistoryMessageDto = {
          messageId: msg.messageId,
          memberId: msg.memberId,
          trainerId: msg.trainerId,
          content: msg.text,
          sentAt: msg.sentAt,
          isFromMember: msg.isFromMember,
          isRead: false,
        };

        if (
          this.selectedChat &&
          this.selectedChat.memberId === mapped.memberId &&
          this.selectedChat.trainerId === mapped.trainerId
        ) {
          this.history = [...this.history, mapped];
        }

        this.handleIncomingMessage(mapped);
      })
    );

    this.subs.push(
      this.chatRt.reconnected$.subscribe(() => {
        this.loadConversations();
      })
    );
  }

  ngOnDestroy(): void {
    this.subs.forEach((s) => s.unsubscribe());
    this.subs = [];
  }

  loadContacts(): void {
    this.loadingContacts = true;

    this.chatApi.getContacts().subscribe({
      next: (res) => {
        this.contacts = res ?? [];
        this.loadingContacts = false;
      },
      error: (err) => {
        console.error('Failed to load contacts', err);
        this.contacts = [];
        this.loadingContacts = false;
      },
    });
  }

  loadConversations(): void {
    this.loadingConversations = true;

    this.chatApi.getConversations().subscribe({
      next: (res) => {
        this.conversations = res ?? [];
        this.loadingConversations = false;

        if (!this.selectedChat && this.conversations.length > 0) {
          this.onSelectConversation(this.conversations[0]);
        }
      },
      error: (err) => {
        console.error('Failed to load conversations', err);

        this.conversations = [];
        this.selected = null;
        this.selectedChat = null;
        this.history = [];
        this.historyKey = null;

        this.loadingConversations = false;
        this.loadingHistory = false;
      },
    });
  }

  onSelectConversation(c: ConversationDto): void {
    this.listTab = 'conversations';

    this.selected = c;
    this.selectedChat = {
      memberId: c.memberId,
      trainerId: c.trainerId,
      peerUserId: c.peerUserId,
      peerFullName: c.peerFullName,
      peerRole: c.peerRole,
      source: 'conversation',
    };

    const idx = this.conversations.findIndex(
      (x) => x.memberId === c.memberId && x.trainerId === c.trainerId
    );
    if (idx >= 0) this.conversations[idx].unreadCount = 0;
    c.unreadCount = 0;

    this.chatApi
      .markAsRead({ memberId: c.memberId, trainerId: c.trainerId })
      .subscribe({
        error: (err) => console.error('mark-as-read failed', err),
      });

    this.history = [];
    this.loadingHistory = true;

    const key = `${c.memberId}-${c.trainerId}`;
    this.historyKey = key;

    this.loadHistory(c.memberId, c.trainerId);
  }

  onSelectContact(c: ContactDto): void {
    this.listTab = 'conversations';

    this.selected = null;
    this.selectedChat = {
      memberId: c.memberId,
      trainerId: c.trainerId,
      peerUserId: c.peerUserId,
      peerFullName: c.peerFullName,
      peerRole: c.peerRole,
      source: 'contact',
    };

    const existing = this.conversations.find(
      (x) => x.memberId === c.memberId && x.trainerId === c.trainerId
    );
    if (existing) {
      this.selected = existing;
      existing.unreadCount = 0;
    }

    this.chatApi
      .markAsRead({ memberId: c.memberId, trainerId: c.trainerId })
      .subscribe({
        error: (err) => console.error('mark-as-read failed', err),
      });

    this.history = [];
    this.loadingHistory = true;

    const key = `${c.memberId}-${c.trainerId}`;
    this.historyKey = key;

    this.loadHistory(c.memberId, c.trainerId);
  }

  loadHistory(memberId: number, trainerId: number): void {
    const key = `${memberId}-${trainerId}`;
    this.historyKey = key;

    this.chatApi.getHistory(memberId, trainerId).subscribe({
      next: (msgs) => {
        if (this.historyKey !== key) return;

        this.history = msgs ?? [];
        this.loadingHistory = false;
      },
      error: (err) => {
        if (this.historyKey !== key) return;

        console.error('Failed to load history', err);
        this.history = [];
        this.loadingHistory = false;
      },
    });
  }

  onMessageSent(): void {
    this.listTab = 'conversations';

    const current = this.selectedChat;
    if (!current) return;

    this.chatApi.getConversations().subscribe({
      next: (res) => {
        this.conversations = res ?? [];

        if (this.selected) {
          const updated = this.conversations.find(
            (x) =>
              x.memberId === current.memberId &&
              x.trainerId === current.trainerId
          );
          if (updated) this.selected = updated;
        }
      },
      error: (err) =>
        console.error('Failed to refresh conversations after send', err),
    });
  }

  onConversationCleared(): void {
    const current = this.selectedChat;
    if (!current) return;

    this.conversations = this.conversations.filter(
      (x) =>
        !(
          x.memberId === current.memberId &&
          x.trainerId === current.trainerId
        )
    );

    this.selected = null;
    this.selectedChat = null;
    this.history = [];
    this.loadingHistory = false;
    this.historyKey = null;

    this.listTab = 'contacts';
  }

  private handleIncomingMessage(msg: HistoryMessageDto): void {
    const memberId = msg.memberId;
    const trainerId = msg.trainerId;

    const isCurrentOpen =
      this.selectedChat &&
      this.selectedChat.memberId === memberId &&
      this.selectedChat.trainerId === trainerId;

    const isIncomingFromPeer =
      this.role === 'trainer'
        ? msg.isFromMember === true
        : msg.isFromMember === false;

    const idx = this.conversations.findIndex(
      (c) => c.memberId === memberId && c.trainerId === trainerId
    );

    if (isCurrentOpen) {
      if (isIncomingFromPeer) {
        this.chatApi.markAsRead({ memberId, trainerId }).subscribe({
          error: (err) => console.error('mark-as-read failed', err),
        });
      }
      return;
    }

    if (!isIncomingFromPeer) return;

    if (idx >= 0) {
      this.conversations[idx].unreadCount =
        (this.conversations[idx].unreadCount ?? 0) + 1;

      const conv = this.conversations[idx];
      this.conversations.splice(idx, 1);
      this.conversations.unshift(conv);
    } else {
      this.chatApi.getConversations().subscribe({
        next: (res) => (this.conversations = res ?? []),
        error: (err) =>
          console.error(
            'Failed to refresh conversations after incoming message',
            err
          ),
      });
    }
  }
}

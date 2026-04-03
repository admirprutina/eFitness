import {
  Component,
  ElementRef,
  EventEmitter,
  HostListener,
  Input,
  OnChanges,
  OnDestroy,
  OnInit,
  Output,
  SimpleChanges,
  ViewChild,
} from '@angular/core';
import { Subscription } from 'rxjs';
import { ConversationDto, HistoryMessageDto } from '../../../../api-services/messages/chat-api.models';
import { ChatApiService } from '../../../../api-services/messages/chat-api.service';

import { ChatRealtimeService } from '../../services/chat-realtime.service';
import { RealtimeChatMessage, TypingEvent } from '../../services/chat-realtime.models';

import { AuthService } from '../../../../core/services/auth/auth-service';
import { ConfirmationDialogData } from '../../../shared/components/confirmation-dialog/confirmation-dialog.component';
import { ToastService } from '../../../../core/services/ui/toast.service';

type UiMessage = RealtimeChatMessage;

@Component({
  selector: 'app-chat-window',
  standalone: false,
  templateUrl: './chat-window.component.html',
  styleUrl: './chat-window.component.css',
})
export class ChatWindowComponent implements OnInit, OnDestroy, OnChanges {
  @Input() role: 'member' | 'trainer' = 'trainer';
  @Input() history: HistoryMessageDto[] = [];
  @Input() selectedChat: any | null = null;
  @Input() conversation: ConversationDto | null = null;
  @Input() loadingHistory = false;

  @Output() messageSent = new EventEmitter<void>();
  @Output() conversationCleared = new EventEmitter<void>();

  get peerUserId(): number | null {
    return this.selectedChat?.peerUserId ?? this.conversation?.peerUserId ?? null;
  }

  get peerName(): string {
    return this.selectedChat?.peerFullName ?? this.conversation?.peerFullName ?? 'User';
  }

  get clearDialogData(): ConfirmationDialogData {
    return {
      title: 'Clear conversation',
      message: 'Clear this conversation for you?',
      confirmText: 'Clear',
      cancelText: 'Cancel',
      variant: 'danger',
      loading: this.clearingConversation,
    };
  }

  private currentChatKey: string | null = null;

  @ViewChild('scrollBody') private scrollBody?: ElementRef<HTMLDivElement>;
  @ViewChild('msgInput') private msgInput?: ElementRef<HTMLInputElement>;

  private sub?: Subscription;
  private clearSub?: Subscription;
  private typingSub?: Subscription;

  private typingTimeout: any = null;
  private lastTypingSentAt = 0;
  private readonly typingSendCooldownMs = 450;

  isPeerTyping = false;
  myUserId = 0;
  messages: UiMessage[] = [];
  draftText = '';

  menuOpen = false;
  isClearDialogOpen = false;
  clearingConversation = false;

  constructor(
    private realtime: ChatRealtimeService,
    private auth: AuthService,
    private api: ChatApiService,
    private toastService: ToastService
  ) {}

  async ngOnInit(): Promise<void> {
    this.myUserId = this.auth.getUserIdFromToken() ?? 0;

    await this.realtime.connect();

    this.sub = this.realtime.messages$.subscribe((msg) => {
      if (!this.peerUserId) return;

      const isForThisChat =
        (msg.senderUserId === this.myUserId && msg.receiverUserId === this.peerUserId) ||
        (msg.senderUserId === this.peerUserId && msg.receiverUserId === this.myUserId);

      if (!isForThisChat) return;
      if (this.messages.some(m => m.messageId === msg.messageId)) return;

      const autoScroll = this.shouldAutoScroll();

      this.messages.push(msg);

      if (autoScroll) this.scrollToBottom();

      this.focusInput();
    });

    this.typingSub = this.realtime.typing$.subscribe((e: TypingEvent) => {
      if (!this.peerUserId) return;
      if (e.senderId !== this.peerUserId) return;

      const autoScroll = this.shouldAutoScroll();
      this.isPeerTyping = true;

      if (autoScroll) this.scrollToBottom();

      if (this.typingTimeout) clearTimeout(this.typingTimeout);
      this.typingTimeout = setTimeout(() => {
        const autoScroll2 = this.shouldAutoScroll();
        this.isPeerTyping = false;
        if (autoScroll2) this.scrollToBottom();
      }, 2500);
    });

    this.clearSub = this.realtime.conversationCleared$.subscribe((e) => {
      const chat = this.selectedChat ?? this.conversation;
      if (!chat?.memberId || !chat?.trainerId) return;

      const isSameThread = e.memberId === chat.memberId && e.trainerId === chat.trainerId;
      if (!isSameThread) return;

      if (e.clearedByUserId !== this.myUserId) return;

      this.messages = [];
      this.draftText = '';
      this.scrollToBottom();
      this.focusInput();

      this.conversationCleared.emit();
    });

    this.currentChatKey = this.getChatKey();
    this.rebuildFromHistory();

    this.focusInput();
  }

  ngOnChanges(changes: SimpleChanges): void {
    const newKey = this.getChatKey();

    if (!newKey) {
      this.currentChatKey = null;
      this.messages = [];
      this.resetTypingUi();
      return;
    }

    const chatChanged = newKey !== this.currentChatKey;

    if (chatChanged) {
      this.currentChatKey = newKey;
      this.rebuildFromHistory();
      this.resetTypingUi();
      this.focusInput();
      return;
    }

    if (changes['history']) {
      this.rebuildFromHistory();
    }
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
    this.clearSub?.unsubscribe();
    this.typingSub?.unsubscribe();
    this.resetTypingUi();
  }

  toggleMenu(ev: MouseEvent): void {
    ev.stopPropagation();
    this.menuOpen = !this.menuOpen;
  }

  openClearDialog(ev?: MouseEvent): void {
    ev?.stopPropagation();
    this.menuOpen = false;

    if (!this.chatHasIds()) return;

    this.isClearDialogOpen = true;
  }

  closeClearDialog(): void {
    if (this.clearingConversation) return;

    this.isClearDialogOpen = false;
  }

  confirmClearConversation(): void {
    const chat = this.selectedChat ?? this.conversation;
    if (!chat?.memberId || !chat?.trainerId || this.clearingConversation) return;

    this.clearingConversation = true;

    this.api.clearConversation({ memberId: chat.memberId, trainerId: chat.trainerId })
      .subscribe({
        next: () => {
          this.clearingConversation = false;
          this.isClearDialogOpen = false;

          this.messages = [];
          this.draftText = '';
          this.scrollToBottom();
          this.focusInput();

          this.realtime.emitLocalClear(chat.memberId, chat.trainerId);
          this.conversationCleared.emit();

          this.toastService.show(
            'Success',
            'Conversation deleted successfully.',
            'success'
          );
        },
        error: (e) => {
          this.clearingConversation = false;
          console.error('ClearConversation failed', e);
          this.focusInput();
        }
      });
  }

  chatHasIds(): boolean {
    const chat = this.selectedChat ?? this.conversation;
    return !!chat?.memberId && !!chat?.trainerId;
  }

  isMine(m: UiMessage): boolean {
    return m.senderUserId === this.myUserId;
  }

  canSend(): boolean {
    return !!this.peerUserId && this.myUserId > 0;
  }

  onDraftInput(): void {
    const peerId = this.peerUserId;
    if (!peerId) return;

    if (!this.draftText || !this.draftText.trim()) return;

    const now = Date.now();
    if (now - this.lastTypingSentAt < this.typingSendCooldownMs) return;

    this.lastTypingSentAt = now;
    this.realtime.sendTyping(peerId);
  }

  async send(): Promise<void> {
    const text = this.draftText.trim();
    if (!text || !this.peerUserId) return;

    const autoScroll = this.shouldAutoScroll();

    try {
      await this.realtime.sendMessage(this.peerUserId, text);

      this.draftText = '';
      this.messageSent.emit();

      this.focusInput();

      if (autoScroll) this.scrollToBottom();
    } catch (e) {
      console.error('SendMessage failed', e);
      this.focusInput();
    }
  }

  formatTime(iso: string): string {
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return '';
    return d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  }

  @HostListener('document:click', ['$event'])
  closeMenuOnOutsideClick(event: MouseEvent): void {
    const target = event.target as HTMLElement | null;
    if (target?.closest('.more-wrap')) return;

    this.menuOpen = false;
  }

  private resetTypingUi(): void {
    this.isPeerTyping = false;
    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
      this.typingTimeout = null;
    }
  }

  private getChatKey(): string | null {
    const chat = this.selectedChat ?? this.conversation;
    if (!chat?.memberId || !chat?.trainerId) return null;
    return `${chat.memberId}-${chat.trainerId}`;
  }

  private rebuildFromHistory(): void {
    if (!this.peerUserId) {
      this.messages = [];
      return;
    }

    this.messages = (this.history ?? []).map(h => this.mapHistoryToUi(h));
    this.scrollToBottom();
    this.focusInput();
  }

  private mapHistoryToUi(h: HistoryMessageDto): UiMessage {
    const amIMember = this.role === 'member';

    const senderUserId =
      h.isFromMember
        ? (amIMember ? this.myUserId : this.peerUserId ?? 0)
        : (amIMember ? this.peerUserId ?? 0 : this.myUserId);

    const receiverUserId =
      h.isFromMember
        ? (amIMember ? this.peerUserId ?? 0 : this.myUserId)
        : (amIMember ? this.myUserId : this.peerUserId ?? 0);

    return {
      messageId: h.messageId,
      memberId: h.memberId,
      trainerId: h.trainerId,
      senderUserId,
      receiverUserId,
      text: h.content,
      sentAt: h.sentAt,
      isFromMember: h.isFromMember
    };
  }

  private focusInput(): void {
    requestAnimationFrame(() => {
      this.msgInput?.nativeElement.focus();
    });
  }

  private shouldAutoScroll(thresholdPx = 120): boolean {
    const el = this.scrollBody?.nativeElement;
    if (!el) return true;

    const distanceFromBottom = el.scrollHeight - el.scrollTop - el.clientHeight;
    return distanceFromBottom <= thresholdPx;
  }

  private scrollToBottom(): void {
    requestAnimationFrame(() => {
      const el = this.scrollBody?.nativeElement;
      if (!el) return;
      el.scrollTop = el.scrollHeight;
    });
  }
}
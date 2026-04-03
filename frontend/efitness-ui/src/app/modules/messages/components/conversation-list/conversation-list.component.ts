import { AfterViewInit, Component, EventEmitter, Input, Output } from '@angular/core';
import { createIcons, icons } from 'lucide';

import { ConversationDto, ContactDto } from '../../../../api-services/messages/chat-api.models';

@Component({
  selector: 'app-conversation-list',
  standalone: false,
  templateUrl: './conversation-list.component.html',
  styleUrl: './conversation-list.component.css',
})
export class ConversationListComponent implements AfterViewInit {
  @Input() role: 'member' | 'trainer' = 'trainer';

  @Input() conversations: ConversationDto[] = [];
  @Input() contacts: ContactDto[] = [];

  @Input() selectedPeerUserId: number | null = null;

  @Input() loadingConversations = false;
  @Input() loadingContacts = false;

  @Output() selectConversation = new EventEmitter<ConversationDto>();
  @Output() selectContact = new EventEmitter<ContactDto>();

  @Input() activeTab: 'conversations' | 'contacts' = 'conversations';
  @Output() activeTabChange = new EventEmitter<'conversations' | 'contacts'>();

  searchTerm = '';

  ngAfterViewInit(): void {
    createIcons({ icons });
  }

  setTab(tab: 'conversations' | 'contacts'): void {
    this.activeTab = tab;
    this.searchTerm = '';
    this.activeTabChange.emit(tab);
  }

  onSelectConversation(c: ConversationDto): void {
    c.unreadCount = 0;
    this.selectConversation.emit(c);
  }

  onSelectContact(c: ContactDto): void {
    this.selectContact.emit(c);
  }

  isActiveByPeerUserId(peerUserId?: number | null): boolean {
    if (!peerUserId) return false;
    return this.selectedPeerUserId === peerUserId;
  }

  formatTime(iso?: string | Date | null): string {
    if (!iso) return '';
    const d = typeof iso === 'string' ? new Date(iso) : iso;
    if (Number.isNaN(d.getTime())) return '';
    return d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  }

  get filteredConversations(): ConversationDto[] {
    const q = this.searchTerm.trim().toLowerCase();
    if (!q) return this.conversations;

    return this.conversations.filter(c =>
      (c.peerFullName ?? '').toLowerCase().includes(q) ||
      (c.lastMessage ?? '').toLowerCase().includes(q)
    );
  }

  get filteredContacts(): ContactDto[] {
    const q = this.searchTerm.trim().toLowerCase();
    if (!q) return this.contacts;

    return this.contacts.filter(c =>
      (c.peerFullName ?? '').toLowerCase().includes(q) ||
      (c.peerRole ?? '').toLowerCase().includes(q)
    );
  }
}

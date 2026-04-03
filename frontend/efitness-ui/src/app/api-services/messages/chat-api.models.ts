export interface ConversationDto {
  memberId: number;
  trainerId: number;
  peerUserId: number;
  peerFullName: string;
  peerRole: string;
  lastMessage: string;
  lastMessageAt: string;
  unreadCount: number;
}

export interface HistoryMessageDto {
  messageId: number;
  memberId: number;
  trainerId: number;
  content: string;
  sentAt: string;
  isFromMember: boolean;
  isRead: boolean;
}

export interface ContactDto {
  memberId: number;
  trainerId: number;
  peerUserId: number;
  peerFullName: string;
  peerRole: 'Member' | 'Trainer';
}

export interface ClearConversationRequest {
  memberId: number;
  trainerId: number;
}

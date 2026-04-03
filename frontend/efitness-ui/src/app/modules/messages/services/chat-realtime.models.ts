export interface RealtimeChatMessage {
  messageId: number;
  memberId: number;
  trainerId: number;
  senderUserId: number;
  receiverUserId: number;
  text: string;
  sentAt: string;
  isFromMember: boolean;
}

export interface ConversationClearedEvent {
  memberId: number;
  trainerId: number;
  clearedByUserId: number;
}

export interface TypingEvent {
  senderId: number;
  timestamp: string;
}

export type ReactionCountByType = Record<string, number>;

export interface CreateReactionRequest {
  userId: number;
  feedbackId: number;
  reactionType: string;
}

export interface CreateReactionDto {
  reactionId: number;
  userId: number;
  feedbackId: number;
  reactionType: string;
}

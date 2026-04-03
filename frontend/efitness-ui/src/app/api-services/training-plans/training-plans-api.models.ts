export interface PageResult<T> {
  total: number;
  items: T;
}

export interface TrainingPlanListItem {
  trainingPlanId: number;
  name: string;
  description?: string | null;
  durationDays: number;
  createdAtUtc: string;
  memberId: number;
  memberFullName: string;
  sessionCount: number;
}

export type GetTrainingPlansParams = {
  search?: string;
  memberId?: number | null;
  sessionId?: number | null;
  minDurationDays?: number | null;
  maxDurationDays?: number | null;

  sortBy?: 'name' | 'duration' | 'created' | 'member';
  sortDir?: 'asc' | 'desc';

  page?: number;
  pageSize?: number;
};

export interface TrainingPlanDetailsDto {
  trainingPlanId: number;
  memberId: number;
  memberFullName: string;
  trainerId: number;
  name: string;
  description: string;
  durationDays: number;
  createdAtUtc: string;
  sessions: TrainingPlanDetailsSessionDto[];
}

export interface TrainingPlanDetailsSessionDto {
  sessionId: number;
  sessionName: string;
  description: string;
  defaultDurationMinutes: number;
  dayOrder: number;
  notes?: string | null;
}

export type CreateTrainingPlanRequest = {
  memberId: number;
  name: string;
  description: string;
  durationDays: number;
  sessions: CreateTrainingPlanSessionItem[];
};

export type CreateTrainingPlanSessionItem = {
  sessionId: number;
  dayOrder: number;
  notes?: string | null;
};

export type UpdateTrainingPlanRequest = {
  memberId: number;
  name: string;
  description: string;
  durationDays: number;
  sessions: UpdateTrainingPlanSessionItem[];
};

export type UpdateTrainingPlanSessionItem = {
  sessionId: number;
  dayOrder: number;
  notes?: string | null;
};

export type MemberLookupDto = {
  memberId: number;
  fullName: string;
};

export type TrainingSessionLookupDto = {
  sessionId: number;
  name: string;
  defaultDurationMinutes: number;
};

export interface MemberTrainingPlanListItem {
  trainingPlanId: number;
  name: string;
  trainerName: string;
  durationDays: number;
  sessionsCount: number;
}

export type GetMemberTrainingPlansParams = {
  search?: string;
  page?: number;
  pageSize?: number;
};

export interface MemberTrainingPlanDetailsDto {
  trainingPlanId: number;
  name: string;
  description: string;
  durationDays: number;
  trainerName: string;
  sessions: MemberTrainingPlanSessionDto[];
}

export interface MemberTrainingPlanSessionDto {
  trainingPlanSessionId: number;
  sessionId: number;
  name: string;
  description: string;
  defaultDurationMinutes: number;
  dayOrder: number;
  notes?: string | null;
}
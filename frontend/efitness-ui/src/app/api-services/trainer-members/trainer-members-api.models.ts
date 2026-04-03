export interface TrainerMemberListItemDto {
  memberId: number;
  memberFullName: string;
  height: number | null;
  weight: number | null;
  trainingGoal: string;
  fitnessPreference: string | null;
  assignedAt: string;
}

export interface TrainerMemberDetailsDto {
  memberId: number;
  memberFullName: string;
  height: number | null;
  weight: number | null;
  trainingGoal: string;
  fitnessPreference: string | null;
  joinedAt: string;
  assignedAt: string;
}

export interface PageResult<T> {
  total: number;
  items: T;
}

export interface GetMyTrainerMembersParams {
  search?: string;
  page?: number;
  pageSize?: number;
}
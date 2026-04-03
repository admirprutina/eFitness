export interface TrainerAssignmentTrainerListItem {
  trainerId: number;
  fullName: string;
  email: string;
  specialization: string;
  activeMembersCount: number;
}

export interface TrainerMemberListItem {
  assignmentId: number;
  memberId: number;
  memberFullName: string;
  email: string;
  assignedAt: string;
  status: string;
}

export interface AvailableMemberForAssignmentItem {
  memberId: number;
  fullName: string;
  email: string;
}

export interface PageResult<T> {
  total: number;
  items: T;
}

export type GetTrainersForAssignmentsParams = {
  search?: string;
  sortBy?: 'name' | 'email' | 'specialization' | 'members';
  sortDir?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
};

export type CreateTrainerAssignmentRequest = {
  trainerId: number;
  memberId: number;
};
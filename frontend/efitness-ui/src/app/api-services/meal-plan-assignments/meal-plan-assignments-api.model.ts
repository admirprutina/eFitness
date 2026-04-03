export interface MealPlanAssignmentListItem {
  assignmentId: number;
  memberId: number;
  memberFullName: string;
  memberEmail: string;
  mealPlanId: number;
  mealPlanName: string;
  durationDays: number;
  assignedAt: string;
  status: string;
  notes: string | null;
}

export interface MealPlanForAssignment {
  mealPlanId: number;
  name: string;
  description: string;
  durationDays: number;
}

export interface MemberForAssignment {
  memberId: number;
  fullName: string;
  email: string;
}

export interface PageResult<T> {
  total: number;
  items: T;
}

export type GetMealPlanAssignmentsParams = {
  search?: string;
  status?: string;
  memberId?: number;
  sortBy?: 'assignedAt' | 'memberName' | 'mealPlanName' | 'status';
  sortDir?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
};

export type CreateMealPlanAssignmentRequest = {
  memberId: number;
  mealPlanId: number;
  notes?: string | null;
};

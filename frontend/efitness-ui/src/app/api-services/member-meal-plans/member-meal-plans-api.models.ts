export interface MemberMealPlanListItem {
  assignmentId: number;
  mealPlanId: number;
  name: string;
  description: string;
  durationDays: number;
  mealsCount: number;
  assignedAt: string;
  status: string;
  notes: string | null;
}

export interface MealItemDto {
  mealId: number;
  name: string;
  calories: number;
  protein: number;
}

export interface MemberMealPlanDetailsDto {
  assignmentId: number;
  mealPlanId: number;
  name: string;
  description: string;
  durationDays: number;
  assignedAt: string;
  status: string;
  notes: string | null;
  meals: MealItemDto[];
}

export interface PageResult<T> {
  total: number;
  items: T;
}

export type GetMemberMealPlansParams = {
  search?: string;
  status?: string;
  assignedFrom?: string;
  sortBy?: 'assignedAt' | 'name' | 'duration' | 'status';
  sortDir?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
};

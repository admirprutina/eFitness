import { Component, OnDestroy, OnInit } from '@angular/core';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { MealPlanAssignmentsApiService } from '../../../api-services/meal-plan-assignments/meal-plan-assignments-api.service';
import { ToastService } from '../../../core/services/ui/toast.service';
import {
  MealPlanAssignmentListItem,
  MealPlanForAssignment,
  MemberForAssignment,
  PageResult,
} from '../../../api-services/meal-plan-assignments/meal-plan-assignments-api.model';

type SortBy = 'assignedAt' | 'memberName' | 'mealPlanName' | 'status';
type SortDir = 'asc' | 'desc';

@Component({
  selector: 'app-trainer-meal-plan-assignments',
  standalone: false,
  templateUrl: './meal-plan-assignments.component.html',
  styleUrls: ['./meal-plan-assignments.component.css'],
})
export class TrainerMealPlanAssignmentsComponent implements OnInit, OnDestroy {
  items: MealPlanAssignmentListItem[] = [];
  total = 0;

  loading = true;
  loadError: string | null = null;

  // Filters — 5 params
  search = '';
  statusFilter = '';
  memberIdFilter: number | null = null;
  sortBy: SortBy = 'assignedAt';
  sortDir: SortDir = 'desc';

  page = 1;
  pageSize = 10;
  pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 },
    { label: '50', value: 50 },
  ];

  // Modal state
  showModal = false;
  mealPlans: MealPlanForAssignment[] = [];
  members: MemberForAssignment[] = [];
  selectedMemberId: number | null = null;
  selectedMealPlanId: number | null = null;
  notes = '';
  submitting = false;
  formError: string | null = null;

  private searchChanged$ = new Subject<string>();
  private sub = new Subscription();
  private lastAppliedKey = '';

  constructor(
    private readonly api: MealPlanAssignmentsApiService,
    private readonly toast: ToastService
  ) {}

  ngOnInit(): void {
    this.loadAssignments();
    this.sub.add(
      this.searchChanged$
        .pipe(debounceTime(300), distinctUntilChanged())
        .subscribe(() => {
          this.page = 1;
          this.loadAssignments();
        })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get busy(): boolean {
    return this.loading;
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil((this.total ?? 0) / (this.pageSize ?? 10)));
  }

  onSearchChanged(): void {
    this.searchChanged$.next((this.search ?? '').trim());
  }

  onFilterChanged(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadAssignments();
  }

  clearFilters(): void {
    if (this.busy) return;
    this.search = '';
    this.statusFilter = '';
    this.memberIdFilter = null;
    this.sortBy = 'assignedAt';
    this.sortDir = 'desc';
    this.page = 1;
    this.pageSize = 10;
    this.loadAssignments();
  }

  toggleSort(col: SortBy): void {
    if (this.busy) return;
    if (this.sortBy === col) {
      this.sortDir = this.sortDir === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortBy = col;
      this.sortDir = 'asc';
    }
    this.page = 1;
    this.loadAssignments();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadAssignments();
  }

  prevPage(): void {
    if (this.busy || this.page <= 1) return;
    this.page--;
    this.loadAssignments();
  }

  nextPage(): void {
    if (this.busy || this.page >= this.totalPages) return;
    this.page++;
    this.loadAssignments();
  }

  retry(): void {
    if (this.loading) return;
    this.loadAssignments();
  }

  openModal(): void {
    this.selectedMemberId = null;
    this.selectedMealPlanId = null;
    this.notes = '';
    this.formError = null;
    this.showModal = true;

    if (this.members.length === 0) {
      this.api.getMembers().subscribe({
        next: (members) => (this.members = members),
      });
    }

    if (this.mealPlans.length === 0) {
      this.api.getMealPlans().subscribe({
        next: (plans) => (this.mealPlans = plans),
      });
    }
  }

  closeModal(): void {
    if (this.submitting) return;
    this.showModal = false;
  }

  submitAssignment(): void {
    if (this.submitting) return;
    if (!this.selectedMemberId || !this.selectedMealPlanId) {
      this.formError = 'Please select both a member and a meal plan.';
      return;
    }

    this.submitting = true;
    this.formError = null;

    this.api
      .createAssignment({
        memberId: this.selectedMemberId,
        mealPlanId: this.selectedMealPlanId,
        notes: this.notes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.submitting = false;
          this.showModal = false;
          this.toast.show('Success', 'Meal plan assigned successfully.', 'success');
          this.page = 1;
          this.loadAssignments();
        },
        error: (err: any) => {
          this.submitting = false;
          this.formError = err?.error?.message ?? 'Failed to assign meal plan.';
        },
      });
  }

  removeAssignment(item: MealPlanAssignmentListItem): void {
    if (this.busy) return;
    if (!confirm(`Remove meal plan assignment for ${item.memberFullName}?`)) return;

    this.api.deleteAssignment(item.assignmentId).subscribe({
      next: () => {
        this.toast.show('Success', 'Assignment removed successfully.', 'success');
        this.loadAssignments();
      },
      error: (err: any) => {
        this.toast.show('Error', err?.error?.message ?? 'Failed to remove assignment.', 'error');
      },
    });
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
        return 'badge badge-active';
      case 'inactive':
        return 'badge badge-inactive';
      default:
        return 'badge';
    }
  }

  private loadAssignments(): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      status: this.statusFilter,
      memberId: this.memberIdFilter,
      sortBy: this.sortBy,
      sortDir: this.sortDir,
      page: this.page,
      pageSize: this.pageSize,
    });

    if (this.loading && key === this.lastAppliedKey) return;
    this.lastAppliedKey = key;

    this.loading = true;
    this.loadError = null;

    this.api
      .getAssignments({
        search: (this.search ?? '').trim() || undefined,
        status: this.statusFilter || undefined,
        memberId: this.memberIdFilter ?? undefined,
        sortBy: this.sortBy,
        sortDir: this.sortDir,
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res: PageResult<MealPlanAssignmentListItem[]>) => {
          this.items = res?.items ?? [];
          this.total = res?.total ?? 0;
          if (this.page > this.totalPages) this.page = this.totalPages;
          this.loading = false;
        },
        error: (err: any) => {
          this.loading = false;
          this.loadError = err?.error?.message ?? 'Failed to load assignments.';
        },
      });
  }
}

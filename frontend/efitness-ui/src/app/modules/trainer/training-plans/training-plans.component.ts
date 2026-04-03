import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { TrainingPlansApiService } from '../../../api-services/training-plans/training-plans-api.service';
import {
  PageResult,
  TrainingPlanListItem,
  MemberLookupDto,
  TrainingSessionLookupDto,
} from '../../../api-services/training-plans/training-plans-api.models';
import { ConfirmationDialogData } from '../../shared/components/confirmation-dialog/confirmation-dialog.component';
import { ToastService } from '../../../core/services/ui/toast.service';

type SortBy = 'name' | 'duration' | 'created' | 'member';
type SortDir = 'asc' | 'desc';

type FilterSnapshot = {
  search: string;
  memberId: number | null;
  sessionId: number | null;
  minDurationDays: number | null;
  maxDurationDays: number | null;
};

type SelectOption = {
  label: string;
  value: number | null;
};

@Component({
  selector: 'app-training-plans',
  standalone: false,
  templateUrl: './training-plans.component.html',
  styleUrls: ['./training-plans.component.css'],
})
export class TrainingPlansComponent implements OnInit, OnDestroy {
  items: TrainingPlanListItem[] = [];
  total = 0;

  members: MemberLookupDto[] = [];
  sessions: TrainingSessionLookupDto[] = [];

  membersLoading = false;
  membersError: string | null = null;

  sessionsLoading = false;
  sessionsError: string | null = null;

  loading = true;
  loadError: string | null = null;
  deletingId: number | null = null;

  search = '';
  memberId: number | null = null;
  sessionId: number | null = null;
  minDurationDays: number | null = null;
  maxDurationDays: number | null = null;

  sortBy: SortBy = 'created';
  sortDir: SortDir = 'desc';

  page = 1;
  pageSize = 10;

  isDeleteDialogOpen = false;
  trainingPlanToDelete: TrainingPlanListItem | null = null;

  memberOptions: SelectOption[] = [
    { label: 'All members', value: null }
  ];

  sessionOptions: SelectOption[] = [
    { label: 'All sessions', value: null }
  ];

  pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 },
    { label: '50', value: 50 }
  ];

  private filtersChanged$ = new Subject<FilterSnapshot>();
  private sub = new Subscription();
  private lastAppliedKey = '';

  constructor(
    private trainingPlansApi: TrainingPlansApiService,
    private router: Router,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.loadMembersLookup();
    this.loadSessionsLookup();
    this.loadTrainingPlans();

    this.sub.add(
      this.filtersChanged$
        .pipe(
          debounceTime(300),
          distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
        )
        .subscribe(() => {
          const min = this.minDurationDays ?? null;
          const max = this.maxDurationDays ?? null;
          if (min !== null && max !== null && min > max) return;

          this.page = 1;
          this.loadTrainingPlans();
        })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get busy(): boolean {
    return this.loading || this.deletingId !== null;
  }

  get totalPages(): number {
    const pages = Math.ceil((this.total ?? 0) / (this.pageSize ?? 10));
    return Math.max(1, pages);
  }

  get deleteDialogData(): ConfirmationDialogData {
    return {
      title: 'Delete training plan',
      message: this.trainingPlanToDelete
        ? `Are you sure you want to delete "${this.trainingPlanToDelete.name}"? This action cannot be undone.`
        : 'Are you sure you want to delete this training plan? This action cannot be undone.',
      confirmText: 'Delete',
      cancelText: 'Cancel',
      variant: 'danger',
      loading:
        this.trainingPlanToDelete !== null &&
        this.deletingId === this.trainingPlanToDelete.trainingPlanId,
    };
  }

  retry(): void {
    if (this.loading) return;
    this.loadTrainingPlans();
  }

  retryMembers(): void {
    if (this.membersLoading) return;
    this.loadMembersLookup();
  }

  retrySessions(): void {
    if (this.sessionsLoading) return;
    this.loadSessionsLookup();
  }

  goToCreate(): void {
    if (this.busy) return;
    this.router.navigate(['/trainer/training-plans/new']);
  }

  edit(id: number): void {
    if (this.busy) return;
    this.router.navigate(['/trainer/training-plans', id, 'edit']);
  }

  openDeleteDialog(item: TrainingPlanListItem): void {
    if (this.busy) return;

    this.trainingPlanToDelete = item;
    this.isDeleteDialogOpen = true;
  }

  closeDeleteDialog(): void {
    if (this.deletingId !== null) return;

    this.isDeleteDialogOpen = false;
    this.trainingPlanToDelete = null;
  }

  confirmDelete(): void {
    if (!this.trainingPlanToDelete || this.busy) return;

    const item = this.trainingPlanToDelete;
    this.deletingId = item.trainingPlanId;

    this.trainingPlansApi.deleteTrainingPlan(item.trainingPlanId).subscribe({
      next: () => {
        this.deletingId = null;
        this.isDeleteDialogOpen = false;
        this.trainingPlanToDelete = null;

        this.toastService.show(
          'Success',
          'Training plan deleted successfully.',
          'success'
        );

        this.loadTrainingPlans();
      },
      error: (err: any) => {
        this.deletingId = null;
        this.loadError = err?.error?.message ?? 'Failed to delete training plan.';
      },
    });
  }

  onFiltersChanged(): void {
    const snap: FilterSnapshot = {
      search: (this.search ?? '').trim(),
      memberId: this.memberId ?? null,
      sessionId: this.sessionId ?? null,
      minDurationDays: this.minDurationDays ?? null,
      maxDurationDays: this.maxDurationDays ?? null,
    };

    this.filtersChanged$.next(snap);
  }

  clearFilters(): void {
    if (this.busy) return;

    this.search = '';
    this.memberId = null;
    this.sessionId = null;
    this.minDurationDays = null;
    this.maxDurationDays = null;

    this.sortBy = 'created';
    this.sortDir = 'desc';

    this.page = 1;
    this.pageSize = 10;

    this.loadTrainingPlans();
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
    this.loadTrainingPlans();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadTrainingPlans();
  }

  prevPage(): void {
    if (this.busy) return;
    if (this.page <= 1) return;

    this.page--;
    this.loadTrainingPlans();
  }

  nextPage(): void {
    if (this.busy) return;
    if (this.page >= this.totalPages) return;

    this.page++;
    this.loadTrainingPlans();
  }

  formatDate(value: string): string {
    if (!value) return '-';

    const d = new Date(value);
    if (Number.isNaN(d.getTime())) return '-';

    return d.toLocaleDateString();
  }

  private syncMemberOptions(): void {
    this.memberOptions = [
      { label: 'All members', value: null },
      ...this.members.map((m) => ({
        label: m.fullName,
        value: m.memberId,
      })),
    ];
  }

  private syncSessionOptions(): void {
    this.sessionOptions = [
      { label: 'All sessions', value: null },
      ...this.sessions.map((s) => ({
        label: `${s.name} (${s.defaultDurationMinutes} min)`,
        value: s.sessionId,
      })),
    ];
  }

  private loadMembersLookup(): void {
    this.membersLoading = true;
    this.membersError = null;

    this.trainingPlansApi.getMembersLookup().subscribe({
      next: (res: MemberLookupDto[]) => {
        this.members = res ?? [];
        this.syncMemberOptions();
        this.membersLoading = false;
      },
      error: (err: any) => {
        this.membersLoading = false;
        this.membersError = err?.error?.message ?? 'Failed to load members.';
      },
    });
  }

  private loadSessionsLookup(): void {
    this.sessionsLoading = true;
    this.sessionsError = null;

    this.trainingPlansApi.getTrainingSessionsLookup().subscribe({
      next: (res: TrainingSessionLookupDto[]) => {
        this.sessions = res ?? [];
        this.syncSessionOptions();
        this.sessionsLoading = false;
      },
      error: (err: any) => {
        this.sessionsLoading = false;
        this.sessionsError = err?.error?.message ?? 'Failed to load sessions.';
      },
    });
  }

  private loadTrainingPlans(): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      memberId: this.memberId ?? null,
      sessionId: this.sessionId ?? null,
      minDurationDays: this.minDurationDays ?? null,
      maxDurationDays: this.maxDurationDays ?? null,
      sortBy: this.sortBy,
      sortDir: this.sortDir,
      page: this.page,
      pageSize: this.pageSize,
    });

    if (this.loading && key === this.lastAppliedKey) return;
    this.lastAppliedKey = key;

    this.loading = true;
    this.loadError = null;

    const min = this.minDurationDays ?? null;
    const max = this.maxDurationDays ?? null;

    if (min !== null && max !== null && min > max) {
      this.loading = false;
      this.loadError = 'Min duration cannot be greater than Max duration.';
      return;
    }

    this.trainingPlansApi
      .getTrainingPlans({
        search: (this.search ?? '').trim() || undefined,
        memberId: this.memberId ?? undefined,
        sessionId: this.sessionId ?? undefined,
        minDurationDays: this.minDurationDays ?? undefined,
        maxDurationDays: this.maxDurationDays ?? undefined,
        sortBy: this.sortBy,
        sortDir: this.sortDir,
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res: PageResult<TrainingPlanListItem[]>) => {
          this.items = (res?.items ?? []) as any;
          this.total = res?.total ?? 0;

          if (this.page > this.totalPages) {
            this.page = this.totalPages;
          }

          this.loading = false;
        },
        error: (err: any) => {
          this.loading = false;
          this.loadError = err?.error?.message ?? 'Failed to load training plans.';
        },
      });
  }
}
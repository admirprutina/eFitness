import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { MemberMealPlansApiService } from '../../../api-services/member-meal-plans/member-meal-plans-api.service';
import {
  MemberMealPlanListItem,
  PageResult,
} from '../../../api-services/member-meal-plans/member-meal-plans-api.models';

type SortBy = 'assignedAt' | 'name' | 'duration' | 'status';
type SortDir = 'asc' | 'desc';

@Component({
  selector: 'app-member-meal-plans',
  standalone: false,
  templateUrl: './meal-plans.component.html',
  styleUrls: ['./meal-plans.component.css'],
})
export class MemberMealPlansComponent implements OnInit, OnDestroy {
  items: MemberMealPlanListItem[] = [];
  total = 0;

  loading = true;
  loadError: string | null = null;

  search = '';
  statusFilter = '';
  assignedFrom = '';
  sortBy: SortBy = 'assignedAt';
  sortDir: SortDir = 'desc';

  page = 1;
  pageSize = 6;
  pageSizeOptions = [
    { label: '6', value: 6 },
    { label: '9', value: 9 },
    { label: '12', value: 12 },
  ];

  private readonly searchChanged$ = new Subject<string>();
  private readonly sub = new Subscription();
  private lastAppliedKey = '';

  constructor(
    private readonly api: MemberMealPlansApiService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    this.loadMealPlans();
    this.sub.add(
      this.searchChanged$
        .pipe(debounceTime(300), distinctUntilChanged())
        .subscribe(() => {
          this.page = 1;
          this.loadMealPlans();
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
    return Math.max(1, Math.ceil((this.total ?? 0) / (this.pageSize ?? 6)));
  }

  onSearchChanged(): void {
    this.searchChanged$.next((this.search ?? '').trim());
  }

  onFilterChanged(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadMealPlans();
  }

  clearFilters(): void {
    if (this.busy) return;
    this.search = '';
    this.statusFilter = '';
    this.assignedFrom = '';
    this.sortBy = 'assignedAt';
    this.sortDir = 'desc';
    this.page = 1;
    this.pageSize = 6;
    this.loadMealPlans();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadMealPlans();
  }

  prevPage(): void {
    if (this.busy || this.page <= 1) return;
    this.page--;
    this.loadMealPlans();
  }

  nextPage(): void {
    if (this.busy || this.page >= this.totalPages) return;
    this.page++;
    this.loadMealPlans();
  }

  toggleSortDir(): void {
    if (this.busy) return;
    this.sortDir = this.sortDir === 'asc' ? 'desc' : 'asc';
    this.page = 1;
    this.loadMealPlans();
  }

  retry(): void {
    if (this.loading) return;
    this.loadMealPlans();
  }

  openDetails(assignmentId: number): void {
    this.router.navigate(['/member/nutrition', assignmentId]);
  }

  getStatusClass(status: string): string {
    return status?.toLowerCase() === 'active' ? 'badge badge-active' : 'badge badge-inactive';
  }

  private loadMealPlans(): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      status: this.statusFilter,
      assignedFrom: this.assignedFrom,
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
      .getMealPlans({
        search: (this.search ?? '').trim() || undefined,
        status: this.statusFilter || undefined,
        assignedFrom: this.assignedFrom || undefined,
        sortBy: this.sortBy,
        sortDir: this.sortDir,
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res: PageResult<MemberMealPlanListItem[]>) => {
          this.items = res?.items ?? [];
          this.total = res?.total ?? 0;
          if (this.page > this.totalPages) this.page = this.totalPages;
          this.loading = false;
        },
        error: (err: any) => {
          this.loading = false;
          this.loadError = err?.error?.message ?? 'Failed to load meal plans.';
        },
      });
  }
}

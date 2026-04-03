import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { TrainingPlansApiService } from '../../../api-services/training-plans/training-plans-api.service';
import {
  PageResult,
  MemberTrainingPlanListItem,
} from '../../../api-services/training-plans/training-plans-api.models';

type FilterSnapshot = {
  search: string;
  pageSize: number;
};

@Component({
  selector: 'app-training-plans',
  standalone: false,
  templateUrl: './training-plans.component.html',
  styleUrls: ['./training-plans.component.css'],
})
export class TrainingPlansComponent implements OnInit, OnDestroy {
  items: MemberTrainingPlanListItem[] = [];
  total = 0;

  loading = true;
  loadError: string | null = null;

  search = '';

  page = 1;
  pageSize = 6;

  pageSizeOptions = [
    { label: '6', value: 6 },
    { label: '9', value: 9 },
    { label: '12', value: 12 },
  ];

  private filtersChanged$ = new Subject<FilterSnapshot>();
  private sub = new Subscription();
  private lastAppliedKey = '';

  constructor(
    private trainingPlansApi: TrainingPlansApiService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadTrainingPlans();

    this.sub.add(
      this.filtersChanged$
        .pipe(
          debounceTime(300),
          distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
        )
        .subscribe(() => {
          this.page = 1;
          this.loadTrainingPlans();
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
    const pages = Math.ceil((this.total ?? 0) / (this.pageSize ?? 6));
    return Math.max(1, pages);
  }

  retry(): void {
    if (this.loading) return;
    this.loadTrainingPlans();
  }

  onFiltersChanged(): void {
    const snap: FilterSnapshot = {
      search: (this.search ?? '').trim(),
      pageSize: this.pageSize,
    };

    this.filtersChanged$.next(snap);
  }

  clearFilters(): void {
    if (this.busy) return;

    this.search = '';
    this.page = 1;
    this.pageSize = 6;

    this.loadTrainingPlans();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadTrainingPlans();
  }

  prevPage(): void {
    if (this.busy || this.page <= 1) return;
    this.page--;
    this.loadTrainingPlans();
  }

  nextPage(): void {
    if (this.busy || this.page >= this.totalPages) return;
    this.page++;
    this.loadTrainingPlans();
  }

  openDetails(id: number): void {
    this.router.navigate(['/member/workouts', id]);
  }

  private loadTrainingPlans(): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      page: this.page,
      pageSize: this.pageSize,
    });

    if (this.loading && key === this.lastAppliedKey) return;
    this.lastAppliedKey = key;

    this.loading = true;
    this.loadError = null;

    this.trainingPlansApi
      .getMemberTrainingPlans({
        search: (this.search ?? '').trim() || undefined,
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res: PageResult<MemberTrainingPlanListItem[]>) => {
          this.items = res?.items ?? [];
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
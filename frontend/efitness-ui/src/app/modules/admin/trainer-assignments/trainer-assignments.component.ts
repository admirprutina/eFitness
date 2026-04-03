import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { TrainerAssignmentsApiService } from '../../../api-services/trainer-assignments/trainer-assignments-api.service';
import {
  TrainerAssignmentTrainerListItem,
  PageResult,
} from '../../../api-services/trainer-assignments/trainer-assignments-api.model';

type SortBy = 'name' | 'email' | 'specialization' | 'members';
type SortDir = 'asc' | 'desc';

@Component({
  selector: 'app-admin-trainer-assignments',
  standalone: false,
  templateUrl: './trainer-assignments.component.html',
  styleUrls: ['./trainer-assignments.component.css'],
})
export class AdminTrainerAssignmentsComponent implements OnInit, OnDestroy {
  items: TrainerAssignmentTrainerListItem[] = [];
  total = 0;

  loading = true;
  loadError: string | null = null;

  search = '';
  sortBy: SortBy = 'name';
  sortDir: SortDir = 'asc';

  page = 1;
  pageSize = 10;

  pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 },
    { label: '50', value: 50 }
  ];

  private searchChanged$ = new Subject<string>();
  private sub = new Subscription();
  private lastAppliedKey = '';

  constructor(
    private trainerAssignmentsService: TrainerAssignmentsApiService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadTrainers();

    this.sub.add(
      this.searchChanged$
        .pipe(
          debounceTime(300),
          distinctUntilChanged()
        )
        .subscribe(() => {
          this.page = 1;
          this.loadTrainers();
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
    const pages = Math.ceil((this.total ?? 0) / (this.pageSize ?? 10));
    return Math.max(1, pages);
  }

  retry(): void {
    if (this.loading) return;
    this.loadTrainers();
  }

  onSearchChanged(): void {
    this.searchChanged$.next((this.search ?? '').trim());
  }

  clearFilters(): void {
    if (this.busy) return;

    this.search = '';
    this.sortBy = 'name';
    this.sortDir = 'asc';
    this.page = 1;
    this.pageSize = 10;

    this.loadTrainers();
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
    this.loadTrainers();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadTrainers();
  }

  prevPage(): void {
    if (this.busy) return;
    if (this.page <= 1) return;

    this.page--;
    this.loadTrainers();
  }

  nextPage(): void {
    if (this.busy) return;
    if (this.page >= this.totalPages) return;

    this.page++;
    this.loadTrainers();
  }

  viewMembers(trainer: TrainerAssignmentTrainerListItem): void {
    if (this.busy) return;

    this.router.navigate(['/admin/trainer-assignments', trainer.trainerId, 'members']);
  }

  private loadTrainers(): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      sortBy: this.sortBy,
      sortDir: this.sortDir,
      page: this.page,
      pageSize: this.pageSize,
    });

    if (this.loading && key === this.lastAppliedKey) return;
    this.lastAppliedKey = key;

    this.loading = true;
    this.loadError = null;

    this.trainerAssignmentsService
      .getTrainers({
        search: (this.search ?? '').trim() || undefined,
        sortBy: this.sortBy,
        sortDir: this.sortDir,
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res: PageResult<TrainerAssignmentTrainerListItem[]>) => {
          this.items = res?.items ?? [];
          this.total = res?.total ?? 0;

          if (this.page > this.totalPages) {
            this.page = this.totalPages;
          }

          this.loading = false;
        },
        error: (err: any) => {
          this.loading = false;
          this.loadError = err?.error?.message ?? 'Failed to load trainers.';
        },
      });
  }
}
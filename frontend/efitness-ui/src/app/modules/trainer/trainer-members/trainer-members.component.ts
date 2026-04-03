import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { TrainerMembersApiService } from '../../../api-services/trainer-members/trainer-members-api.service';
import { TrainerMemberListItemDto } from '../../../api-services/trainer-members/trainer-members-api.models';

@Component({
  selector: 'app-trainer-members',
  standalone: false,
  templateUrl: './trainer-members.component.html',
  styleUrls: ['./trainer-members.component.css'],
})
export class TrainerMembersComponent implements OnInit, OnDestroy {
  items: TrainerMemberListItemDto[] = [];
  total = 0;

  loading = false;
  search = '';

  page = 1;
  pageSize = 10;

  readonly pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 },
    { label: '50', value: 50 },
  ];

  private readonly searchSubject = new Subject<string>();
  private readonly destroy$ = new Subject<void>();

  constructor(
    private trainerMembersApi: TrainerMembersApiService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.load();

    this.searchSubject
      .pipe(
        debounceTime(400),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe(() => {
        this.page = 1;
        this.load();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  get busy(): boolean {
    return this.loading;
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.total / this.pageSize));
  }

  load(): void {
    this.loading = true;

    this.trainerMembersApi
      .getMyMembers({
        search: this.search?.trim() || undefined,
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res) => {
          this.items = res?.items ?? [];
          this.total = res?.total ?? 0;
          this.loading = false;
        },
        error: () => {
          this.items = [];
          this.total = 0;
          this.loading = false;
        },
      });
  }

  onSearchInput(): void {
    this.searchSubject.next(this.search.trim());
  }

  clearSearch(): void {
    this.search = '';
    this.page = 1;
    this.load();
  }

  changePageSize(): void {
    this.page = 1;
    this.load();
  }

  prevPage(): void {
    if (this.busy || this.page <= 1) {
      return;
    }

    this.page--;
    this.load();
  }

  nextPage(): void {
    if (this.busy || this.page >= this.totalPages) {
      return;
    }

    this.page++;
    this.load();
  }

  openDetails(item: TrainerMemberListItemDto): void {
    this.router.navigate(['/trainer/members', item.memberId]);
  }

  formatDate(value: string): string {
    if (!value) return '-';
    return new Date(value).toLocaleDateString();
  }

  formatNumber(value: number | null): string {
    if (value == null) return '-';
    return value.toString();
  }
}
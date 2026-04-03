import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { SupportApiService } from '../../../../api-services/support/support-api.services';
import {
  AdminSupportRequestListItemDto,
  SupportRequestStatus,
} from '../../../../api-services/support/support-api.models';

@Component({
  selector: 'app-support-requests-management',
  standalone: false,
  templateUrl: './support-requests-management.component.html',
  styleUrls: ['./support-requests-management.component.css'],
})
export class SupportRequestsManagementComponent implements OnInit, OnDestroy {
  items: AdminSupportRequestListItemDto[] = [];
  total = 0;
  loading = false;

  searchInput = '';
  createdByUserIdInput = '';
  fromDateInput = '';
  toDateInput = '';

  search = '';
  status: SupportRequestStatus | '' = '';
  createdByUserId: number | null = null;
  fromDate = '';
  toDate = '';

  page = 1;
  pageSize = 10;

  private readonly destroy$ = new Subject<void>();
  private readonly searchChanged$ = new Subject<string>();
  private readonly createdByUserIdChanged$ = new Subject<string>();

  statusOptions = [
    { label: 'All statuses', value: '' },
    { label: 'Open', value: 'Open' },
    { label: 'In Progress', value: 'InProgress' },
    { label: 'Resolved', value: 'Resolved' },
    { label: 'Closed', value: 'Closed' },
  ];

  pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 },
  ];

  constructor(
    private supportApi: SupportApiService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    if (!this.router.url.startsWith('/admin/')) {
      if (this.router.url.startsWith('/trainer/')) {
        this.router.navigate(['/trainer/support']);
        return;
      }

      this.router.navigate(['/member/support']);
      return;
    }

    this.searchChanged$
      .pipe(
        debounceTime(350),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe((value) => {
        this.search = value.trim();
        this.page = 1;
        this.load();
      });

    this.createdByUserIdChanged$
      .pipe(
        debounceTime(350),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe((value) => {
        const normalized = value.trim();
        const parsedUserId = Number(normalized);

        this.createdByUserId =
          normalized === '' || Number.isNaN(parsedUserId)
            ? null
            : parsedUserId;

        this.page = 1;
        this.load();
      });

    this.load();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.searchChanged$.complete();
    this.createdByUserIdChanged$.complete();
  }

  get busy(): boolean {
    return this.loading;
  }

  get totalPages(): number {
    const pages = Math.ceil((this.total ?? 0) / this.pageSize);
    return Math.max(1, pages);
  }

  load(): void {
    this.loading = true;

    this.supportApi
      .getAll({
        status: this.status || undefined,
        search: this.search || undefined,
        createdByUserId: this.createdByUserId,
        fromDate: this.toApiFromDate(this.fromDate),
        toDate: this.toApiToDate(this.toDate),
        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res) => {
          this.items = res?.items ?? [];
          this.total = res?.total ?? 0;

          if (this.page > this.totalPages) {
            this.page = this.totalPages;
          }

          this.loading = false;
        },
        error: (err) => {
          console.error('Failed to load admin support requests', err);
          this.items = [];
          this.total = 0;
          this.loading = false;
        },
      });
  }

  onSearchChange(value: string): void {
    this.searchInput = value ?? '';
    this.searchChanged$.next(this.searchInput);
  }

  onCreatedByUserIdChange(value: string | number | null): void {
    const text = String(value ?? '');
    this.createdByUserIdInput = text;
    this.createdByUserIdChanged$.next(text);
  }

  onStatusChange(event: any): void {
    const rawValue = this.extractSelectValue(event);
    this.status = this.normalizeStatusValue(rawValue);
    this.page = 1;
    this.load();
  }

  onFromDateDraftChange(value: string): void {
    this.fromDateInput = value ?? '';
  }

  onToDateDraftChange(value: string): void {
    this.toDateInput = value ?? '';
  }

  applyFromDate(): void {
    this.fromDate = this.fromDateInput;
    this.page = 1;
    this.load();
  }

  applyToDate(): void {
    this.toDate = this.toDateInput;
    this.page = 1;
    this.load();
  }

  clearFilters(): void {
    this.searchInput = '';
    this.createdByUserIdInput = '';
    this.fromDateInput = '';
    this.toDateInput = '';

    this.search = '';
    this.status = '';
    this.createdByUserId = null;
    this.fromDate = '';
    this.toDate = '';

    this.page = 1;
    this.load();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.load();
  }

  prevPage(): void {
    if (this.busy || this.page <= 1) return;
    this.page--;
    this.load();
  }

  nextPage(): void {
    if (this.busy || this.page >= this.totalPages) return;
    this.page++;
    this.load();
  }

  openDetails(item: AdminSupportRequestListItemDto): void {
    this.router.navigate([item.supportRequestId], { relativeTo: this.route });
  }

  private extractSelectValue(event: any): string {
    if (event == null) return '';

    if (typeof event === 'string') return event;
    if (typeof event === 'number') return String(event);

    if (typeof event === 'object') {
      if (typeof event.value === 'string') return event.value;
      if (typeof event.label === 'string') return event.label;
      if (typeof event.target?.value === 'string') return event.target.value;
    }

    return '';
  }

  private normalizeStatusValue(
    value: string | null | undefined
  ): SupportRequestStatus | '' {
    switch ((value ?? '').trim().toLowerCase()) {
      case 'open':
        return 'Open';
      case 'inprogress':
      case 'in progress':
        return 'InProgress';
      case 'resolved':
        return 'Resolved';
      case 'closed':
        return 'Closed';
      default:
        return '';
    }
  }

  private toApiFromDate(value: string): string | null {
    if (!value) return null;
    return `${value}T00:00:00`;
  }

  private toApiToDate(value: string): string | null {
    if (!value) return null;
    return `${value}T23:59:59.999`;
  }

  getStatusClass(status: SupportRequestStatus): string {
    switch (status) {
      case 'Open':
        return 'status-badge status-badge--open';
      case 'InProgress':
        return 'status-badge status-badge--progress';
      case 'Resolved':
        return 'status-badge status-badge--resolved';
      case 'Closed':
        return 'status-badge status-badge--closed';
      default:
        return 'status-badge';
    }
  }

  getStatusLabel(status: SupportRequestStatus): string {
    switch (status) {
      case 'InProgress':
        return 'In Progress';
      default:
        return status;
    }
  }
}
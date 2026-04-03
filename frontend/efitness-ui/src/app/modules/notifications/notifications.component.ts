import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { finalize, Subject, takeUntil } from 'rxjs';
import { NotificationsApiService } from '../../api-services/notifications/notification-api.service';
import { NotificationListItemDto } from '../../api-services/notifications/notification-api.models';
import { ToastService } from '../../core/services/ui/toast.service';
import {
  ConfirmationDialogData,
} from '../shared/components/confirmation-dialog/confirmation-dialog.component';

@Component({
  selector: 'app-notifications',
  standalone: false,
  templateUrl: './notifications.component.html',
  styleUrls: ['./notifications.component.css'],
})
export class NotificationsComponent implements OnInit, OnDestroy {
  items: NotificationListItemDto[] = [];
  total = 0;
  loading = false;

  filter: 'all' | 'unread' = 'all';
  sortBy: 'time' | 'priority' = 'time';
  page = 1;
  pageSize = 10;

  sortOptions = [
    { label: 'Newest', value: 'time' },
    { label: 'Priority', value: 'priority' }
  ];

  pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 }
  ];

  mutating = false;
  selectedIds = new Set<number>();

  isDeleteAllDialogOpen = false;

  private readonly destroy$ = new Subject<void>();

  constructor(
    private notificationsApi: NotificationsApiService,
    private router: Router,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.load();

    this.notificationsApi.notificationsRefresh$
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.handleIncomingNotification();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  get unreadCount(): number {
    return this.items.filter((x) => !x.isRead).length;
  }

  get hasUnread(): boolean {
    return this.unreadCount > 0;
  }

  get hasSelection(): boolean {
    return this.selectedIds.size > 0;
  }

  get allVisibleSelected(): boolean {
    return (
      this.items.length > 0 &&
      this.items.every((x) => this.selectedIds.has(x.notificationId))
    );
  }

  get busy(): boolean {
    return this.loading || this.mutating;
  }

  get totalPages(): number {
    const pages = Math.ceil((this.total ?? 0) / this.pageSize);
    return Math.max(1, pages);
  }

  get deleteAllDialogData(): ConfirmationDialogData {
    return {
      title: 'Clear all notifications',
      message: 'Are you sure you want to delete all notifications? This action cannot be undone.',
      confirmText: 'Clear all',
      cancelText: 'Cancel',
      variant: 'danger',
      loading: this.mutating,
    };
  }

  load(): void {
    this.loading = true;

    this.notificationsApi
      .getMy({ filter: this.filter, page: this.page, pageSize: this.pageSize })
      .subscribe({
        next: (res) => {
          this.items = res?.items ?? [];
          this.total = res?.total ?? 0;

          if (this.page > this.totalPages) {
            this.page = this.totalPages;
          }

          this.applySorting();
          this.cleanupSelection();

          this.notificationsApi.loadUnreadCount().subscribe();

          this.loading = false;
        },
        error: (err) => {
          console.error('Failed to load notifications', err);
          this.items = [];
          this.total = 0;
          this.clearSelection();
          this.loading = false;
        },
      });
  }

  setFilter(f: 'all' | 'unread'): void {
    if (this.filter === f) return;

    this.filter = f;
    this.page = 1;
    this.clearSelection();
    this.load();
  }

  onSortChange(): void {
    this.applySorting();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.clearSelection();
    this.load();
  }

  prevPage(): void {
    if (this.busy || this.page <= 1) return;
    this.page--;
    this.clearSelection();
    this.load();
  }

  nextPage(): void {
    if (this.busy || this.page >= this.totalPages) return;
    this.page++;
    this.clearSelection();
    this.load();
  }

  onItemClick(n: NotificationListItemDto): void {
    this.markAsRead(n);

    if (n.actionUrl) {
      this.router.navigateByUrl(n.actionUrl);
    }
  }

  markAsRead(n: NotificationListItemDto): void {
    if (!n || n.isRead || this.mutating) return;

    this.notificationsApi.markAsRead(n.notificationId).subscribe({
      next: () => {
        n.isRead = true;
        this.notificationsApi.loadUnreadCount().subscribe();

        if (this.filter === 'unread') {
          this.items = this.items.filter(
            (x) => x.notificationId !== n.notificationId
          );
          this.selectedIds.delete(n.notificationId);
          this.total = Math.max(0, this.total - 1);

          if (this.items.length === 0 && this.total > 0 && this.page > 1) {
            this.page = Math.min(this.page, this.totalPages);
            this.load();
            return;
          }
        }

        this.applySorting();
      },
      error: (err) => console.error('Failed to mark as read', err),
    });
  }

  markAllAsRead(): void {
    if (this.items.length === 0 || this.loading || this.mutating) return;

    this.mutating = true;

    this.notificationsApi
      .markAllAsRead()
      .pipe(
        finalize(() => {
          this.mutating = false;
        })
      )
      .subscribe({
        next: () => {
          this.items = this.items.map((x) => ({ ...x, isRead: true }));
          this.notificationsApi.setUnreadCount(0);

          if (this.filter === 'unread') {
            this.items = [];
            this.total = 0;
            this.clearSelection();
          }

          this.applySorting();

          this.toastService.show(
            'Success',
            'All notifications marked as read.',
            'success'
          );
        },
        error: (err) => {
          console.error('[Notifications] markAllAsRead FAILED', err);
        },
      });
  }

  toggleSelection(notificationId: number, checked: boolean): void {
    if (checked) {
      this.selectedIds.add(notificationId);
    } else {
      this.selectedIds.delete(notificationId);
    }
  }

  isSelected(notificationId: number): boolean {
    return this.selectedIds.has(notificationId);
  }

  toggleSelectAllVisible(checked: boolean): void {
    if (checked) {
      this.items.forEach((x) => this.selectedIds.add(x.notificationId));
    } else {
      this.items.forEach((x) => this.selectedIds.delete(x.notificationId));
    }
  }

  clearSelection(): void {
    this.selectedIds.clear();
  }

  deleteSelected(): void {
    const notificationIds = Array.from(this.selectedIds);

    if (notificationIds.length === 0 || this.loading || this.mutating) {
      return;
    }

    this.mutating = true;

    this.notificationsApi
      .deleteSelected(notificationIds)
      .pipe(
        finalize(() => {
          this.mutating = false;
        })
      )
      .subscribe({
        next: () => {
          const deletedUnreadCount = this.items.filter(
            (x) => this.selectedIds.has(x.notificationId) && !x.isRead
          ).length;

          const deletedCount = this.items.filter((x) =>
            this.selectedIds.has(x.notificationId)
          ).length;

          this.total = Math.max(0, this.total - deletedCount);

          this.notificationsApi.loadUnreadCount().subscribe();

          this.clearSelection();

          if (this.total === 0) {
            this.items = [];
            this.toastService.show(
              'Success',
              'Selected notifications deleted successfully.',
              'success'
            );
            return;
          }

          if (this.page > this.totalPages) {
            this.page = this.totalPages;
          }

          this.load();

          this.toastService.show(
            'Success',
            'Selected notifications deleted successfully.',
            'success'
          );
        },
        error: (err) => {
          console.error('Failed to delete selected notifications', err);
        },
      });
  }

  openDeleteAllDialog(): void {
    if (this.items.length === 0 || this.loading || this.mutating) return;
    this.isDeleteAllDialogOpen = true;
  }

  closeDeleteAllDialog(): void {
    if (this.mutating) return;
    this.isDeleteAllDialogOpen = false;
  }

  confirmDeleteAll(): void {
    if (this.items.length === 0 || this.loading || this.mutating) return;

    this.mutating = true;

    this.notificationsApi
      .deleteAll()
      .pipe(
        finalize(() => {
          this.mutating = false;
        })
      )
      .subscribe({
        next: () => {
          this.items = [];
          this.total = 0;
          this.clearSelection();
          this.notificationsApi.setUnreadCount(0);
          this.applySorting();
          this.isDeleteAllDialogOpen = false;

          this.toastService.show(
            'Success',
            'All notifications deleted successfully.',
            'success'
          );
        },
        error: (err) => {
          console.error('Failed to delete all notifications', err);
        },
      });
  }

  applySorting(): void {
    if (this.sortBy === 'priority') {
      const priorityOrder: Record<string, number> = {
        High: 3,
        Normal: 2,
        Low: 1,
      };

      this.items = [...this.items].sort((a, b) => {
        const priorityDiff =
          (priorityOrder[b.priority ?? 'Low'] ?? 0) -
          (priorityOrder[a.priority ?? 'Low'] ?? 0);

        if (priorityDiff !== 0) {
          return priorityDiff;
        }

        return new Date(b.sentAt).getTime() - new Date(a.sentAt).getTime();
      });

      return;
    }

    this.items = [...this.items].sort(
      (a, b) => new Date(b.sentAt).getTime() - new Date(a.sentAt).getTime()
    );
  }

  private handleIncomingNotification(): void {
    if (this.loading || this.mutating) {
      return;
    }

    const totalBefore = this.total;
    const unreadBefore = this.unreadCount;

    this.notificationsApi.getLatestNotification('all').subscribe({
      next: (latest) => {
        if (!latest) return;

        const alreadyExists = this.items.some(
          (x) => x.notificationId === latest.notificationId
        );

        if (alreadyExists) {
          return;
        }

        this.total = totalBefore + 1;

        if (this.page !== 1) {
          return;
        }

        if (this.filter === 'unread' && latest.isRead) {
          return;
        }

        this.items = [latest, ...this.items];

        if (this.items.length > this.pageSize) {
          this.items = this.items.slice(0, this.pageSize);
        }

        this.applySorting();
        this.cleanupSelection();

        const unreadAfterInsert = this.items.filter((x) => !x.isRead).length;

        if (this.filter === 'all' || this.filter === 'unread') {
        }
      },
      error: (err) => {
        console.error('Failed to fetch latest notification', err);
      },
    });
  }

  private cleanupSelection(): void {
    const visibleIds = new Set(this.items.map((x) => x.notificationId));

    Array.from(this.selectedIds).forEach((id) => {
      if (!visibleIds.has(id)) {
        this.selectedIds.delete(id);
      }
    });
  }
}
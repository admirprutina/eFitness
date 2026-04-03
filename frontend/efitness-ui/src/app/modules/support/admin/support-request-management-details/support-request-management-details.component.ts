import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs';
import { SupportApiService } from '../../../../api-services/support/support-api.services';
import {
  SupportRequestAuditTrailDto,
  SupportRequestDetailsDto,
  SupportRequestStatus,
} from '../../../../api-services/support/support-api.models';
import { ToastService } from '../../../../core/services/ui/toast.service';

@Component({
  selector: 'app-support-request-management-details',
  standalone: false,
  templateUrl: './support-request-management-details.component.html',
  styleUrls: ['./support-request-management-details.component.css'],
})
export class SupportRequestManagementDetailsComponent implements OnInit {
  requestId = 0;
  details: SupportRequestDetailsDto | null = null;

  loading = false;
  replySubmitting = false;
  statusUpdating = false;

  replyMessage = '';
  selectedStatus: SupportRequestStatus | '' = '';

  statusOptions = [
    { label: 'Open', value: 'Open' as SupportRequestStatus },
    { label: 'In Progress', value: 'InProgress' as SupportRequestStatus },
    { label: 'Resolved', value: 'Resolved' as SupportRequestStatus },
    { label: 'Closed', value: 'Closed' as SupportRequestStatus },
  ];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private supportApi: SupportApiService,
    private toastService: ToastService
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

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id || Number.isNaN(id)) {
      this.router.navigate(['../'], { relativeTo: this.route });
      return;
    }

    this.requestId = id;
    this.load();
  }

  get canReply(): boolean {
    return !!this.details && this.details.status !== 'Closed';
  }

  get canUpdateStatus(): boolean {
    return !!this.details && this.details.status !== 'Closed';
  }

  get isReplyInvalid(): boolean {
    return !this.replyMessage.trim();
  }

  get isStatusUnchanged(): boolean {
    return (
      !this.details ||
      !this.selectedStatus ||
      this.selectedStatus === this.details.status
    );
  }

  load(): void {
    this.loading = true;

    this.supportApi.getById(this.requestId).subscribe({
      next: (res) => {
        this.details = res;
        this.selectedStatus = this.normalizeStatusValue(res.status);
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load support request details', err);
        this.details = null;
        this.loading = false;
      },
    });
  }

  goBack(): void {
    this.router.navigate(['../'], { relativeTo: this.route });
  }

  submitReply(): void {
    const message = this.replyMessage.trim();

    if (!this.canReply || !message || this.replySubmitting) {
      return;
    }

    this.replySubmitting = true;

    this.supportApi
      .createReply(this.requestId, { message })
      .pipe(
        finalize(() => {
          this.replySubmitting = false;
        })
      )
      .subscribe({
        next: () => {
          this.replyMessage = '';
          this.toastService.show(
            'Success',
            'Reply sent successfully.',
            'success'
          );
          this.load();
        },
        error: (err) => {
          console.error('Failed to send support reply', err);
        },
      });
  }

  onStatusChange(value: string): void {
    this.selectedStatus = this.normalizeStatusValue(value);
  }

  updateStatus(): void {
    const normalizedStatus = this.normalizeStatusValue(this.selectedStatus);

    if (
      !this.canUpdateStatus ||
      !normalizedStatus ||
      this.isStatusUnchanged ||
      this.statusUpdating
    ) {
      return;
    }

    this.statusUpdating = true;

    this.supportApi
      .updateStatus(this.requestId, {
        status: this.mapStatusToEnumValue(normalizedStatus),
      })
      .pipe(
        finalize(() => {
          this.statusUpdating = false;
        })
      )
      .subscribe({
        next: () => {
          this.toastService.show(
            'Success',
            'Support request status updated successfully.',
            'success'
          );
          this.load();
        },
        error: (err) => {
          console.error('Failed to update support request status', err);
        },
      });
  }

  private normalizeStatusValue(
    value: string | null | undefined
  ): SupportRequestStatus | '' {
    switch ((value ?? '').trim()) {
      case 'Open':
        return 'Open';
      case 'InProgress':
      case 'In Progress':
        return 'InProgress';
      case 'Resolved':
        return 'Resolved';
      case 'Closed':
        return 'Closed';
      default:
        return '';
    }
  }

  private mapStatusToEnumValue(status: SupportRequestStatus): number {
    switch (status) {
      case 'Open':
        return 1;
      case 'InProgress':
        return 2;
      case 'Resolved':
        return 3;
      case 'Closed':
        return 4;
      default:
        return 1;
    }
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

  getAuditTitle(item: SupportRequestAuditTrailDto): string {
    switch (item.actionType) {
      case 'Created':
        return 'Request created';
      case 'ReplyAdded':
        return 'Reply added';
      case 'StatusChanged':
        return 'Status changed';
      default:
        return item.actionType;
    }
  }

  getAuditDescription(item: SupportRequestAuditTrailDto): string {
    if (item.actionType === 'StatusChanged') {
      return `Status changed from ${item.oldValue ?? '-'} to ${item.newValue ?? '-'}.`;
    }

    if (item.actionType === 'ReplyAdded') {
      return item.newValue ?? 'A reply was added.';
    }

    if (item.actionType === 'Created') {
      return `Support request was created with status ${item.newValue ?? 'Open'}.`;
    }

    return item.newValue ?? 'Activity recorded.';
  }
}
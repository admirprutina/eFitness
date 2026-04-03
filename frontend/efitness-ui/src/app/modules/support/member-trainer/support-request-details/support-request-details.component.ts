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
  selector: 'app-support-request-details',
  standalone: false,
  templateUrl: './support-request-details.component.html',
  styleUrls: ['./support-request-details.component.css'],
})
export class SupportRequestDetailsComponent implements OnInit {
  requestId = 0;
  details: SupportRequestDetailsDto | null = null;

  loading = false;
  replySubmitting = false;

  replyMessage = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private supportApi: SupportApiService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    if (this.router.url.startsWith('/admin/')) {
      this.router.navigate(['/admin/support/management']);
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

  get isReplyInvalid(): boolean {
    return !this.replyMessage.trim();
  }

  load(): void {
    this.loading = true;

    this.supportApi.getById(this.requestId).subscribe({
      next: (res) => {
        this.details = res;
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
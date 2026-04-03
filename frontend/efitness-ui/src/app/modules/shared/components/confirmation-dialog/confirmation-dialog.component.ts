import { Component, EventEmitter, Input, Output } from '@angular/core';

export type ConfirmationDialogVariant = 'default' | 'danger';

export interface ConfirmationDialogData {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  variant?: ConfirmationDialogVariant;
  loading?: boolean;
}

@Component({
  selector: 'app-confirmation-dialog',
  standalone: false,
  templateUrl: './confirmation-dialog.component.html',
  styleUrls: ['./confirmation-dialog.component.css'],
})
export class ConfirmationDialogComponent {
  @Input() isOpen = false;

  @Input() data: ConfirmationDialogData = {
    title: '',
    message: '',
    confirmText: 'Confirm',
    cancelText: 'Cancel',
    variant: 'default',
    loading: false,
  };

  @Output() confirm = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  onBackdropClick(): void {
    if (this.data.loading) return;
    this.cancel.emit();
  }

  onCancel(): void {
    if (this.data.loading) return;
    this.cancel.emit();
  }

  onConfirm(): void {
    if (this.data.loading) return;
    this.confirm.emit();
  }
}
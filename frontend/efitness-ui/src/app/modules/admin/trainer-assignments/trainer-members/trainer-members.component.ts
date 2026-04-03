import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TrainerAssignmentsApiService } from '../../../../api-services/trainer-assignments/trainer-assignments-api.service';
import {
  TrainerMemberListItem,
  AvailableMemberForAssignmentItem,
} from '../../../../api-services/trainer-assignments/trainer-assignments-api.model';
import { ConfirmationDialogData } from '../../../shared/components/confirmation-dialog/confirmation-dialog.component';
import { ToastService } from '../../../../core/services/ui/toast.service';

@Component({
  selector: 'app-admin-trainer-members',
  standalone: false,
  templateUrl: './trainer-members.component.html',
  styleUrls: ['./trainer-members.component.css'],
})
export class AdminTrainerMembersComponent implements OnInit {
  trainerId!: number;

  members: TrainerMemberListItem[] = [];
  availableMembers: AvailableMemberForAssignmentItem[] = [];

  loading = true;
  adding = false;
  removingId: number | null = null;

  selectedMemberId: number | null = null;

  isAddMode = false;

  isDeleteDialogOpen = false;
  memberToRemove: TrainerMemberListItem | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private trainerAssignmentsService: TrainerAssignmentsApiService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.trainerId = Number(this.route.snapshot.paramMap.get('trainerId'));
    this.loadData();
  }

  get busy(): boolean {
    return this.loading || this.adding || this.removingId !== null;
  }

  get availableMemberOptions(): { label: string; value: number }[] {
    const assignedIds = new Set(this.members.map((x) => x.memberId));

    return this.availableMembers
      .filter((x) => !assignedIds.has(x.memberId))
      .map((x) => ({
        label: x.fullName,
        value: x.memberId,
      }));
  }

  get deleteDialogData(): ConfirmationDialogData {
    return {
      title: 'Remove member',
      message: this.memberToRemove
        ? `Remove "${this.memberToRemove.memberFullName}" from trainer?`
        : 'Remove this member?',
      confirmText: 'Remove',
      cancelText: 'Cancel',
      variant: 'danger',
      loading:
        this.memberToRemove !== null &&
        this.removingId === this.memberToRemove.assignmentId,
    };
  }

  goBack(): void {
    if (this.busy) return;
    this.router.navigate(['/admin/trainer-assignments']);
  }

  toggleAdd(): void {
    if (this.busy) return;

    this.isAddMode = !this.isAddMode;
    this.selectedMemberId = null;

    if (this.isAddMode) {
      this.loadAvailableMembers();
    }
  }

  addMember(): void {
    if (!this.selectedMemberId || this.busy) return;

    this.adding = true;

    this.trainerAssignmentsService
      .createAssignment({
        trainerId: this.trainerId,
        memberId: this.selectedMemberId,
      })
      .subscribe({
        next: () => {
          this.adding = false;
          this.isAddMode = false;
          this.selectedMemberId = null;
          this.loadData();

          this.toastService.show(
            'Success',
            'Member added successfully.',
            'success'
          );
        },
        error: () => {
          this.adding = false;
          alert('Failed to add member.');
        },
      });
  }

  openRemoveDialog(member: TrainerMemberListItem): void {
    if (this.busy) return;

    this.memberToRemove = member;
    this.isDeleteDialogOpen = true;
  }

  closeRemoveDialog(): void {
    if (this.removingId !== null) return;

    this.isDeleteDialogOpen = false;
    this.memberToRemove = null;
  }

  confirmRemove(): void {
    if (!this.memberToRemove || this.busy) return;

    const m = this.memberToRemove;
    this.removingId = m.assignmentId;

    this.trainerAssignmentsService
      .deleteAssignment(m.assignmentId)
      .subscribe({
        next: () => {
          this.removingId = null;
          this.isDeleteDialogOpen = false;
          this.memberToRemove = null;
          this.loadData();

          if (this.isAddMode) {
            this.loadAvailableMembers();
          }

          this.toastService.show(
            'Success',
            'Member removed successfully.',
            'success'
          );
        },
        error: () => {
          this.removingId = null;
          alert('Failed to remove member.');
        },
      });
  }

  private loadData(): void {
    this.loading = true;

    this.trainerAssignmentsService
      .getTrainerMembers(this.trainerId)
      .subscribe({
        next: (res) => {
          this.members = res ?? [];
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        },
      });
  }

  private loadAvailableMembers(): void {
    this.trainerAssignmentsService
      .getAvailableMembers()
      .subscribe({
        next: (res) => {
          this.availableMembers = res ?? [];
        },
      });
  }
}
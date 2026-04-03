import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgForm } from '@angular/forms';

import { TrainingPlansApiService } from '../../../../api-services/training-plans/training-plans-api.service';
import {
  UpdateTrainingPlanRequest,
  TrainingPlanDetailsDto,
  MemberLookupDto,
  TrainingSessionLookupDto,
} from '../../../../api-services/training-plans/training-plans-api.models';
import { ToastService } from '../../../../core/services/ui/toast.service';

type SelectOption = {
  label: string;
  value: number | null;
};

type TrainingPlanSessionFormItem = {
  sessionId: number | null;
  dayOrder: number | null;
  notes: string;
};

type EditTrainingPlanModel = {
  memberId: number | null;
  name: string;
  description: string;
  durationDays: number | null;
  sessions: TrainingPlanSessionFormItem[];
};

@Component({
  selector: 'app-training-plan-edit',
  standalone: false,
  templateUrl: './training-plan-edit.component.html',
  styleUrls: ['./training-plan-edit.component.css'],
})
export class TrainingPlanEditComponent implements OnInit {
  trainingPlanId!: number;

  model: EditTrainingPlanModel = {
    memberId: null,
    name: '',
    description: '',
    durationDays: null,
    sessions: [],
  };

  members: MemberLookupDto[] = [];
  memberOptions: SelectOption[] = [];

  sessionsLookup: TrainingSessionLookupDto[] = [];
  sessionOptions: SelectOption[] = [];

  membersLoading = false;
  membersError: string | null = null;

  sessionsLoading = false;
  sessionsError: string | null = null;

  loading = true;
  saving = false;
  error: string | null = null;
  submitted = false;
  showForm = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private trainingPlansApi: TrainingPlansApiService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.error = 'Invalid training plan id.';
      this.loading = false;
      this.showForm = false;
      return;
    }

    this.trainingPlanId = id;

    this.loadMembersLookup();
    this.loadSessionsLookup();
    this.loadTrainingPlan();
  }

  get busy(): boolean {
    return this.loading || this.saving;
  }

  cancel(): void {
    if (this.saving) return;
    this.router.navigate(['/trainer/training-plans']);
  }

  retryMembers(): void {
    if (this.membersLoading || this.saving) return;
    this.loadMembersLookup();
  }

  retrySessions(): void {
    if (this.sessionsLoading || this.saving) return;
    this.loadSessionsLookup();
  }

  addSession(): void {
    if (this.saving) return;
    this.model.sessions.push(this.createEmptySession());
  }

  removeSession(index: number): void {
    if (this.saving) return;
    if (this.model.sessions.length <= 1) return;

    this.model.sessions.splice(index, 1);
  }

  save(form: NgForm): void {
    if (this.saving || this.loading) return;

    this.submitted = true;
    this.error = null;

    this.normalizeModel();

    const validationError = this.validateModel(form);
    if (validationError) {
      this.error = validationError;
      return;
    }

    const body: UpdateTrainingPlanRequest = {
      memberId: this.model.memberId!,
      name: this.model.name.trim(),
      description: this.model.description.trim(),
      durationDays: this.model.durationDays!,
      sessions: this.model.sessions.map((x) => ({
        sessionId: x.sessionId!,
        dayOrder: x.dayOrder!,
        notes: x.notes.trim() || null,
      })),
    };

    this.saving = true;

    this.trainingPlansApi.updateTrainingPlan(this.trainingPlanId, body).subscribe({
      next: () => {
        this.toastService.show(
          'Success',
          'Training plan updated successfully.',
          'success'
        );
        this.router.navigate(['/trainer/training-plans']);
      },
      error: (err: any) => {
        this.saving = false;
        this.error = err?.error?.message ?? 'Failed to update training plan.';
      },
    });
  }

  trackByIndex(index: number): number {
    return index;
  }

  private createEmptySession(): TrainingPlanSessionFormItem {
    return {
      sessionId: null,
      dayOrder: null,
      notes: '',
    };
  }

  private loadTrainingPlan(): void {
    this.trainingPlansApi.getById(this.trainingPlanId).subscribe({
      next: (res: TrainingPlanDetailsDto) => {
        this.model = {
          memberId: res.memberId,
          name: res.name,
          description: res.description,
          durationDays: res.durationDays,
          sessions: (res.sessions ?? []).map((x) => ({
            sessionId: x.sessionId,
            dayOrder: x.dayOrder,
            notes: x.notes ?? '',
          })),
        };

        if (this.model.sessions.length === 0) {
          this.model.sessions = [this.createEmptySession()];
        }

        this.loading = false;
        this.showForm = true;
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Failed to load training plan.';
        this.loading = false;
        this.showForm = false;
      },
    });
  }

  private loadMembersLookup(): void {
    this.membersLoading = true;
    this.membersError = null;

    this.trainingPlansApi.getMembersLookup().subscribe({
      next: (res: MemberLookupDto[]) => {
        this.members = res ?? [];
        this.memberOptions = this.members.map((m) => ({
          label: m.fullName,
          value: m.memberId,
        }));

        this.membersLoading = false;

        if ((this.model.memberId == null || this.model.memberId === 0) && this.members.length > 0) {
          this.model.memberId = this.members[0].memberId;
        }
      },
      error: (err: any) => {
        this.membersLoading = false;
        this.membersError = err?.error?.message ?? 'Failed to load members.';
        this.memberOptions = [];
      },
    });
  }

  private loadSessionsLookup(): void {
    this.sessionsLoading = true;
    this.sessionsError = null;

    this.trainingPlansApi.getTrainingSessionsLookup().subscribe({
      next: (res: TrainingSessionLookupDto[]) => {
        this.sessionsLookup = res ?? [];
        this.sessionOptions = this.sessionsLookup.map((s) => ({
          label: `${s.name} (${s.defaultDurationMinutes} min)`,
          value: s.sessionId,
        }));

        this.sessionsLoading = false;
      },
      error: (err: any) => {
        this.sessionsLoading = false;
        this.sessionsError = err?.error?.message ?? 'Failed to load training sessions.';
        this.sessionOptions = [];
      },
    });
  }

  private normalizeModel(): void {
    this.model.name = (this.model.name ?? '').trimStart();
    this.model.description = (this.model.description ?? '').trimStart();

    this.model.sessions = (this.model.sessions ?? []).map((x) => ({
      sessionId: x.sessionId ?? null,
      dayOrder: x.dayOrder ?? null,
      notes: (x.notes ?? '').trimStart(),
    }));
  }

  private validateModel(form: NgForm): string | null {
    if (form.invalid) {
      form.control.markAllAsTouched();
    }

    if (!this.model.memberId) {
      return 'Member is required.';
    }

    const name = (this.model.name ?? '').trim();
    if (!name) {
      return 'Name is required.';
    }

    if (name.length > 100) {
      return 'Name must be at most 100 characters.';
    }

    const description = (this.model.description ?? '').trim();
    if (!description) {
      return 'Description is required.';
    }

    if (description.length > 2000) {
      return 'Description must be at most 2000 characters.';
    }

    if (this.model.durationDays == null || this.model.durationDays <= 0) {
      return 'Duration days must be greater than 0.';
    }

    if (this.model.durationDays > 365) {
      return 'Duration days must be less than or equal to 365.';
    }

    if (!this.model.sessions || this.model.sessions.length === 0) {
      return 'At least one session is required.';
    }

    for (let i = 0; i < this.model.sessions.length; i++) {
      const item = this.model.sessions[i];

      if (!item.sessionId) {
        return `Session is required for row ${i + 1}.`;
      }

      if (item.dayOrder == null || item.dayOrder <= 0) {
        return `Day order must be greater than 0 for row ${i + 1}.`;
      }

      if (this.model.durationDays != null && item.dayOrder > this.model.durationDays) {
        return `Day order cannot be greater than duration days for row ${i + 1}.`;
      }

      if ((item.notes ?? '').trim().length > 500) {
        return `Notes must be at most 500 characters for row ${i + 1}.`;
      }
    }

    if (form.invalid) {
      return 'Please fix the validation errors before saving.';
    }

    return null;
  }
}
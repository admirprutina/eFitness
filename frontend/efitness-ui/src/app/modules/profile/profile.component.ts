import { Component, OnDestroy, OnInit } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { ProfileApiService } from '../../api-services/profiles/profile-api.service';
import {
  MyProfileDto,
  UpdateAdminProfileRequest,
  UpdateMemberProfileRequest,
  UpdateTrainerProfileRequest,
} from '../../api-services/profiles/profile-api.models';
import { ToastService } from '../../core/services/ui/toast.service';

@Component({
  selector: 'app-profile',
  standalone: false,
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css'],
})
export class ProfileComponent implements OnInit, OnDestroy {
  profile: MyProfileDto | null = null;
  editableProfile: MyProfileDto | null = null;

  loading = false;
  saving = false;
  editMode = false;
  submitted = false;

  private readonly destroy$ = new Subject<void>();

  constructor(
    private profileApi: ProfileApiService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  load(): void {
    this.loading = true;

    this.profileApi
      .getMyProfile()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (res) => {
          this.profile = res;
          this.editableProfile = this.cloneProfile(res);
          this.loading = false;
        },
        error: (err) => {
          console.error('Failed to load profile', err);
          this.profile = null;
          this.editableProfile = null;
          this.loading = false;
        },
      });
  }

  enterEdit(): void {
    if (!this.profile) return;

    this.editMode = true;
    this.submitted = false;
    this.editableProfile = this.cloneProfile(this.profile);
  }

  cancel(): void {
    this.editMode = false;
    this.submitted = false;
    this.editableProfile = this.profile ? this.cloneProfile(this.profile) : null;
  }

  save(): void {
    if (!this.editableProfile || !this.isFormValid()) {
      this.submitted = true;
      return;
    }

    this.saving = true;
    this.submitted = true;

    const payload = this.buildPayload();

    this.profileApi.updateMyProfile(payload).subscribe({
      next: () => {
        this.profile = this.cloneProfile(this.editableProfile!);
        this.editMode = false;
        this.submitted = false;
        this.saving = false;

        this.toastService.show(
          'Success',
          'Profile updated successfully.',
          'success'
        );
      },
      error: (err) => {
        console.error('Failed to update profile', err);
        this.saving = false;
      },
    });
  }

  isFormValid(): boolean {
    if (!this.editableProfile) return false;

    switch (this.editableProfile.role) {
      case 'Member':
        return this.validateMember();
      case 'Trainer':
        return this.validateTrainer();
      case 'Admin':
        return this.validateAdmin();
      default:
        return false;
    }
  }

  hasError(fieldName: string): boolean {
    return this.submitted && !this.isFieldValid(fieldName);
  }

  isFieldValid(fieldName: string): boolean {
    if (!this.editableProfile) return false;

    switch (fieldName) {
      case 'height':
        return (
          this.editableProfile.height == null || this.editableProfile.height > 0
        );

      case 'weight':
        return (
          this.editableProfile.weight == null || this.editableProfile.weight > 0
        );

      case 'fitnessPreference':
        return this.maxLengthValid(this.editableProfile.fitnessPreference, 100);

      case 'trainingGoal':
        return this.maxLengthValid(this.editableProfile.trainingGoal, 200);

      case 'specialization':
        return this.maxLengthValid(this.editableProfile.specialization, 100);

      case 'experience':
        return this.maxLengthValid(this.editableProfile.experience, 100);

      case 'certificates':
        return this.maxLengthValid(this.editableProfile.certificates, 300);

      case 'education':
        return this.maxLengthValid(this.editableProfile.education, 200);

      case 'position':
        return this.maxLengthValid(this.editableProfile.position, 100);

      case 'department':
        return this.maxLengthValid(this.editableProfile.department, 100);

      default:
        return true;
    }
  }

  getErrorMessage(fieldName: string): string {
    if (!this.editableProfile) return '';

    switch (fieldName) {
      case 'height':
        return 'Height must be greater than 0.';

      case 'weight':
        return 'Weight must be greater than 0.';

      case 'fitnessPreference':
        return 'Fitness preference cannot be longer than 100 characters.';

      case 'trainingGoal':
        return 'Training goal cannot be longer than 200 characters.';

      case 'specialization':
        return 'Specialization cannot be longer than 100 characters.';

      case 'experience':
        return 'Experience cannot be longer than 100 characters.';

      case 'certificates':
        return 'Certificates cannot be longer than 300 characters.';

      case 'education':
        return 'Education cannot be longer than 200 characters.';

      case 'position':
        return 'Position cannot be longer than 100 characters.';

      case 'department':
        return 'Department cannot be longer than 100 characters.';

      default:
        return '';
    }
  }

  private validateMember(): boolean {
    return (
      this.isFieldValid('height') &&
      this.isFieldValid('weight') &&
      this.isFieldValid('fitnessPreference') &&
      this.isFieldValid('trainingGoal')
    );
  }

  private validateTrainer(): boolean {
    return (
      this.isFieldValid('specialization') &&
      this.isFieldValid('experience') &&
      this.isFieldValid('certificates') &&
      this.isFieldValid('education')
    );
  }

  private validateAdmin(): boolean {
    return (
      this.isFieldValid('position') &&
      this.isFieldValid('department')
    );
  }

  private maxLengthValid(value: string | null | undefined, max: number): boolean {
    if (value == null) return true;
    return value.trim().length <= max;
  }

  private buildPayload():
    | UpdateMemberProfileRequest
    | UpdateTrainerProfileRequest
    | UpdateAdminProfileRequest {
    const profile = this.editableProfile!;

    switch (profile.role) {
      case 'Member':
        return {
          height: profile.height,
          weight: profile.weight,
          fitnessPreference: this.normalizeString(profile.fitnessPreference),
          trainingGoal: this.normalizeString(profile.trainingGoal),
        };

      case 'Trainer':
        return {
          specialization: this.normalizeString(profile.specialization),
          experience: this.normalizeString(profile.experience),
          certificates: this.normalizeString(profile.certificates),
          education: this.normalizeString(profile.education),
        };

      case 'Admin':
        return {
          position: this.normalizeString(profile.position),
          department: this.normalizeString(profile.department),
        };

      default:
        return {};
    }
  }

  private normalizeString(value: string | null | undefined): string | null {
    if (value == null) return null;

    const trimmed = value.trim();
    return trimmed.length > 0 ? trimmed : null;
  }

  private cloneProfile(profile: MyProfileDto): MyProfileDto {
    return {
      ...profile,
    };
  }
}
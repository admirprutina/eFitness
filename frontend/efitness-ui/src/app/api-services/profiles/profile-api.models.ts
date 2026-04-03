export type ProfileRole = 'Member' | 'Trainer' | 'Admin';

export interface MyProfileDto {
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  registeredAt: string;
  isActive: boolean;
  role: ProfileRole;

  // Member
  memberId: number | null;
  joinedAt: string | null;
  trainingGoal: string | null;
  height: number | null;
  weight: number | null;
  fitnessPreference: string | null;

  // Trainer
  trainerId: number | null;
  specialization: string | null;
  experience: string | null;
  certificates: string | null;
  education: string | null;

  // Admin
  adminId: number | null;
  position: string | null;
  department: string | null;
}

export interface UpdateMemberProfileRequest {
  height?: number | null;
  weight?: number | null;
  fitnessPreference?: string | null;
  trainingGoal?: string | null;
}

export interface UpdateTrainerProfileRequest {
  specialization?: string | null;
  experience?: string | null;
  certificates?: string | null;
  education?: string | null;
}

export interface UpdateAdminProfileRequest {
  position?: string | null;
  department?: string | null;
}

export type UpdateMyProfileRequest =
  | UpdateMemberProfileRequest
  | UpdateTrainerProfileRequest
  | UpdateAdminProfileRequest;
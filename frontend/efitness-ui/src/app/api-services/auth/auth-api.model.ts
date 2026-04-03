export interface LoginRequest {
  email: string;
  password: string;
  recaptchaToken?: string | null;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
  recaptchaToken: string | null;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc?: string;

  user: {
    userId: number;
    email: string;
    firstName?: string;
    lastName?: string;
    role: 'Admin' | 'Trainer' | 'Member';
    memberId: number | null;
    trainerId: number | null;
    adminId: number | null;
  };
}
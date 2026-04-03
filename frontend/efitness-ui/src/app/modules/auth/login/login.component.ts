import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth/auth-service';
import { LoginRequest, LoginResponse } from '../../../api-services/auth/auth-api.model';
import { FirebaseMessagingService } from '../../../core/services/firebase/firebase-messaging.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;

  backendError: string | null = null;
  isSubmitting = false;
  submitted = false;

  showPassword = false;

  failedAttempts = 0;
  recaptchaToken: string | null = null;
  forceRecaptcha = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private firebaseMessaging: FirebaseMessagingService
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]],
    });
  }

  ngOnInit(): void {
    const rememberedEmail = localStorage.getItem('forceRecaptchaEmail');
    if (rememberedEmail) {
      this.forceRecaptcha = true;
      this.loginForm.patchValue({ email: rememberedEmail });
    }
  }

  get email(): FormControl {
    return this.loginForm.get('email') as FormControl;
  }

  get password(): FormControl {
    return this.loginForm.get('password') as FormControl;
  }

  get showRecaptcha(): boolean {
    return this.forceRecaptcha || this.failedAttempts >= 3;
  }

  private extractErrorCode(err: HttpErrorResponse): string | null {
    const e: any = err.error;
    if (!e || typeof e === 'string') return null;
    return e.code || e.errorCode || e.error || null;
  }

  private extractErrorMessage(err: HttpErrorResponse): string {
    const e: any = err.error;
    if (!e) return '';
    if (typeof e === 'string') return e;
    return e.Detail || e.detail || e.title || e.message || '';
  }

  onRecaptchaToken(token: string | null) {
    this.recaptchaToken = token;
    if (token) this.backendError = null;
  }

  onSubmit() {
    this.submitted = true;
    this.backendError = null;

    if (this.loginForm.invalid || this.isSubmitting) return;

    if (this.showRecaptcha && !this.recaptchaToken) {
      this.backendError = 'Please complete the reCAPTCHA.';
      return;
    }

    this.isSubmitting = true;

    const payload: LoginRequest = {
      email: this.email.value,
      password: this.password.value,
      recaptchaToken: this.showRecaptcha ? (this.recaptchaToken ?? undefined) : undefined
    };

    this.authService.login(payload).subscribe({
      next: async (res: LoginResponse) => {
        this.isSubmitting = false;

        this.failedAttempts = 0;
        this.forceRecaptcha = false;
        this.recaptchaToken = null;
        localStorage.removeItem('forceRecaptchaEmail');

        await this.firebaseMessaging.requestPermission();

        const role = (res.user?.role ?? this.authService.getRoleFromToken() ?? '').toLowerCase();

        if (role.includes('admin')) {
          this.router.navigate(['/admin/dashboard']);
        } else if (role.includes('trainer')) {
          this.router.navigate(['/trainer/dashboard']);
        } else {
          this.router.navigate(['/member/dashboard']);
        }
      },
      error: (err: HttpErrorResponse) => {
        this.isSubmitting = false;
        this.recaptchaToken = null;

        if (err.status === 0) {
          this.backendError =
            'Cannot reach API. Make sure backend is running and HTTPS certificate is trusted.';
          return;
        }

        const code = this.extractErrorCode(err);
        const msg = this.extractErrorMessage(err);
        const msgLower = msg.toLowerCase();

        if ((err.status === 400 && msgLower.includes('recaptcha')) || code === 'recaptcha_required') {
          this.forceRecaptcha = true;
          this.failedAttempts = Math.max(this.failedAttempts, 3);
          localStorage.setItem('forceRecaptchaEmail', this.email.value);
          this.backendError = 'Please complete the reCAPTCHA.';
          return;
        }

        if (err.status === 409 || err.status === 404) {
          this.failedAttempts++;
          this.backendError = 'Wrong email or password.';
          return;
        }

        if (err.status === 400) {
          this.backendError = msg || 'Invalid login request.';
          return;
        }

        this.backendError = 'An unexpected error occurred. Please try again.';
      },
    });
  }
}
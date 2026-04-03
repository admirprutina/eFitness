import { Component } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  FormGroup,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth/auth-service';
import { RegisterRequest, LoginResponse } from '../../../api-services/auth/auth-api.model';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css'],
})
export class RegisterComponent {
  registerForm: FormGroup;

  recaptchaToken: string | null = null;
  backendError: string | null = null;
  isSubmitting = false;
  submitted = false;
  showPasswords = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group(
      {
        firstName: ['', [Validators.required]],
        lastName: ['', [Validators.required]],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', [Validators.required]],
      },
      { validators: [this.passwordsMatchValidator] }
    );
  }

  private passwordsMatchValidator(group: AbstractControl): ValidationErrors | null {
    const password = group.get('password')?.value;
    const confirm = group.get('confirmPassword')?.value;

    if (!password || !confirm) return null;
    return password === confirm ? null : { passwordMismatch: true };
  }

  get firstName(): FormControl {
    return this.registerForm.get('firstName') as FormControl;
  }
  get lastName(): FormControl {
    return this.registerForm.get('lastName') as FormControl;
  }
  get email(): FormControl {
    return this.registerForm.get('email') as FormControl;
  }
  get password(): FormControl {
    return this.registerForm.get('password') as FormControl;
  }
  get confirmPassword(): FormControl {
    return this.registerForm.get('confirmPassword') as FormControl;
  }

  onRecaptchaToken(token: string | null): void {
    this.recaptchaToken = token;
    if (token) this.backendError = null;
  }

  onSubmit(): void {
    this.submitted = true;
    this.backendError = null;

    if (this.registerForm.invalid || this.isSubmitting) return;

    if (!this.recaptchaToken) {
      this.backendError = 'Please complete the reCAPTCHA.';
      return;
    }

    this.isSubmitting = true;

    const payload: RegisterRequest = {
      firstName: this.firstName.value,
      lastName: this.lastName.value,
      email: this.email.value,
      password: this.password.value,
      confirmPassword: this.confirmPassword.value,
      recaptchaToken: this.recaptchaToken,
    };

    this.authService.register(payload).subscribe({
      next: (_res: LoginResponse) => {
        this.isSubmitting = false;
        this.router.navigate(['/member/dashboard']);
      },
      error: (err: HttpErrorResponse) => {
        this.isSubmitting = false;

        const code =
          err.error?.code ||
          err.error?.errorCode ||
          err.error?.error ||
          null;

        const message: string =
          err.error?.detail ||
          err.error?.title ||
          err.error?.message ||
          '';

        if (code === 'recaptcha_required' || message.toLowerCase().includes('recaptcha')) {
          this.backendError =
            'reCAPTCHA validation failed. Please complete the reCAPTCHA and try again.';
          this.recaptchaToken = null;
          return;
        }

        if (err.status === 409) {
          this.backendError = 'A user with this email already exists.';
          return;
        }

        this.backendError = 'An unexpected error occurred. Please try again.';
      },
    });
  }
}

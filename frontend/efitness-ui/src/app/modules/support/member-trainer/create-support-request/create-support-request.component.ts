import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs';
import { SupportApiService } from '../../../../api-services/support/support-api.services';
import { ToastService } from '../../../../core/services/ui/toast.service';

@Component({
  selector: 'app-create-support-request',
  standalone: false,
  templateUrl: './create-support-request.component.html',
  styleUrls: ['./create-support-request.component.css'],
})
export class CreateSupportRequestComponent implements OnInit {
  subject = '';
  description = '';

  submitting = false;

  constructor(
    private supportApi: SupportApiService,
    private router: Router,
    private route: ActivatedRoute,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    if (this.router.url.startsWith('/admin/')) {
      this.router.navigate(['/admin/support/management']);
    }
  }

  get isSubjectInvalid(): boolean {
    return !this.subject.trim();
  }

  get isDescriptionInvalid(): boolean {
    return !this.description.trim();
  }

  get isFormInvalid(): boolean {
    return this.isSubjectInvalid || this.isDescriptionInvalid;
  }

  goBack(): void {
    this.router.navigate(['../'], { relativeTo: this.route });
  }

  submit(): void {
    const subject = this.subject.trim();
    const description = this.description.trim();

    if (!subject || !description || this.submitting) {
      return;
    }

    this.submitting = true;

    this.supportApi
      .create({
        subject,
        description,
      })
      .pipe(
        finalize(() => {
          this.submitting = false;
        })
      )
      .subscribe({
        next: (res) => {
          this.toastService.show(
            'Success',
            'Support request submitted successfully.',
            'success'
          );

          const createdId = res?.id;

          if (createdId) {
            this.router.navigate(['../', createdId], {
              relativeTo: this.route,
            });
            return;
          }

          this.router.navigate(['../'], { relativeTo: this.route });
        },
        error: (err) => {
          console.error('Failed to create support request', err);
        },
      });
  }
}
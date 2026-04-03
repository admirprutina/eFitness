import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { TrainingPlansApiService } from '../../../../api-services/training-plans/training-plans-api.service';
import { MemberTrainingPlanDetailsDto } from '../../../../api-services/training-plans/training-plans-api.models';

@Component({
  selector: 'app-training-plans-details',
  standalone: false,
  templateUrl: './training-plans-details.component.html',
  styleUrls: ['./training-plans-details.component.css'],
})
export class TrainingPlansDetailsComponent implements OnInit, OnDestroy {
  item: MemberTrainingPlanDetailsDto | null = null;

  loading = true;
  loadError: string | null = null;

  private sub = new Subscription();

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private trainingPlansApi: TrainingPlansApiService
  ) {}

  ngOnInit(): void {
    this.sub.add(
      this.route.paramMap.subscribe(params => {
        const id = Number(params.get('id'));

        if (!id || Number.isNaN(id)) {
          this.loading = false;
          this.loadError = 'Invalid training plan id.';
          return;
        }

        this.loadTrainingPlan(id);
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  retry(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id || Number.isNaN(id) || this.loading) return;

    this.loadTrainingPlan(id);
  }

  goBack(): void {
    this.router.navigate(['/member/workouts']);
  }

  trackBySessionId(index: number, item: any): number {
    return item.trainingPlanSessionId;
  }

  private loadTrainingPlan(id: number): void {
    this.loading = true;
    this.loadError = null;
    this.item = null;

    this.trainingPlansApi.getMemberTrainingPlanById(id).subscribe({
      next: (res: MemberTrainingPlanDetailsDto) => {
        this.item = res;
        this.loading = false;
      },
      error: (err: any) => {
        this.loading = false;
        this.loadError = err?.error?.message ?? 'Failed to load training plan details.';
      },
    });
  }
}
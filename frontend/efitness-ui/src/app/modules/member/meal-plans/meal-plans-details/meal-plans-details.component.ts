import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';

import { MemberMealPlansApiService } from '../../../../api-services/member-meal-plans/member-meal-plans-api.service';
import { MemberMealPlanDetailsDto } from '../../../../api-services/member-meal-plans/member-meal-plans-api.models';

@Component({
  selector: 'app-meal-plans-details',
  standalone: false,
  templateUrl: './meal-plans-details.component.html',
  styleUrls: ['./meal-plans-details.component.css'],
})
export class MealPlansDetailsComponent implements OnInit, OnDestroy {
  item: MemberMealPlanDetailsDto | null = null;

  loading = true;
  loadError: string | null = null;

  private sub = new Subscription();

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly api: MemberMealPlansApiService
  ) {}

  ngOnInit(): void {
    this.sub.add(
      this.route.paramMap.subscribe(params => {
        const id = Number(params.get('id'));
        if (!id || Number.isNaN(id)) {
          this.loading = false;
          this.loadError = 'Invalid meal plan id.';
          return;
        }
        this.loadDetails(id);
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  retry(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id || Number.isNaN(id) || this.loading) return;
    this.loadDetails(id);
  }

  goBack(): void {
    this.router.navigate(['/member/nutrition']);
  }

  getStatusClass(status: string): string {
    return status?.toLowerCase() === 'active' ? 'badge badge-active' : 'badge badge-inactive';
  }

  private loadDetails(id: number): void {
    this.loading = true;
    this.loadError = null;
    this.item = null;

    this.api.getMealPlanById(id).subscribe({
      next: (res: MemberMealPlanDetailsDto) => {
        this.item = res;
        this.loading = false;
      },
      error: (err: any) => {
        this.loading = false;
        this.loadError = err?.error?.message ?? 'Failed to load meal plan details.';
      },
    });
  }
}

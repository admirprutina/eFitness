import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { SubscriptionActivityApiService } from '../../../api-services/subscription-activity/subscription-activity-api.service';
import { SubscriptionActivityDto } from '../../../api-services/subscription-activity/subscription-activity-api.model';

@Component({
  selector: 'app-admin-subscription-activities',
  standalone: false,
  templateUrl: './subscription-activities.component.html',
  styleUrls: ['./subscription-activities.component.css'],
})
export class AdminSubscriptionActivitiesComponent implements OnInit, OnDestroy {
  activities: SubscriptionActivityDto[] = [];
  filtered: SubscriptionActivityDto[] = [];
  loading = true;
  error: string | null = null;
  filterType = '';

  private sub = new Subscription();

  constructor(private activityService: SubscriptionActivityApiService) {}

  ngOnInit(): void {
    this.load();
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  load(): void {
    this.loading = true;
    this.error = null;
    this.sub.add(
      this.activityService.getActivities().subscribe({
        next: data => {
          this.activities = data;
          this.applyFilter();
          this.loading = false;
        },
        error: () => {
          this.error = 'Failed to load activity logs.';
          this.loading = false;
        },
      })
    );
  }

  onFilterChange(): void {
    this.applyFilter();
  }

  private applyFilter(): void {
    if (!this.filterType) {
      this.filtered = this.activities;
    } else {
      this.filtered = this.activities.filter(a => a.activityType === this.filterType);
    }
  }

  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleString();
  }

  getTypeClass(type: string): string {
    if (type === 'created') return 'badge badge-created';
    if (type === 'cancelled') return 'badge badge-cancelled';
    if (type === 'expired') return 'badge badge-expired';
    return 'badge';
  }
}

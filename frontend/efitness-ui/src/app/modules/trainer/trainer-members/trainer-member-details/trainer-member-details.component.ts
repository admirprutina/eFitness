import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TrainerMembersApiService } from '../../../../api-services/trainer-members/trainer-members-api.service';
import { TrainerMemberDetailsDto } from '../../../../api-services/trainer-members/trainer-members-api.models';

@Component({
  selector: 'app-trainer-member-details',
  standalone: false,
  templateUrl: './trainer-member-details.component.html',
  styleUrls: ['./trainer-member-details.component.css'],
})
export class TrainerMemberDetailsComponent implements OnInit {
  memberId = 0;
  item: TrainerMemberDetailsDto | null = null;

  loading = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private trainerMembersApi: TrainerMembersApiService
  ) {}

  ngOnInit(): void {
    const memberIdParam = this.route.snapshot.paramMap.get('memberId');
    this.memberId = Number(memberIdParam);

    if (!this.memberId) {
      this.goBack();
      return;
    }

    this.load();
  }

  load(): void {
    this.loading = true;

    this.trainerMembersApi.getMyMemberDetails(this.memberId).subscribe({
      next: (res) => {
        this.item = res;
        this.loading = false;
      },
      error: () => {
        this.item = null;
        this.loading = false;
      },
    });
  }

  goBack(): void {
    this.router.navigate(['/trainer/members']);
  }

  formatDate(value: string): string {
    if (!value) {
      return '-';
    }

    return new Date(value).toLocaleDateString();
  }

  formatNumber(value: number | null): string {
    if (value == null) {
      return '-';
    }

    return value.toString();
  }
}
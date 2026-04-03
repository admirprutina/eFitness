import { Component, EventEmitter, Input, OnChanges, OnDestroy, Output, SimpleChanges } from '@angular/core';
import { Observable, Subscription, forkJoin } from 'rxjs';
import { ReviewsService } from '../../../../../core/services/reviews/reviews-service';
import { ReactionsService } from '../../../../../core/services/reactions/reactions-service';
import { AuthService } from '../../../../../core/services/auth/auth-service';
import { GetProductReviewDto } from '../../../../../api-services/reviews/reviews-api.model';
import { ReactionCountByType } from '../../../../../api-services/reactions/reactions-api.model';

@Component({
  selector: 'app-product-reviews',
  standalone: false,
  templateUrl: './product-reviews.component.html',
  styleUrls: ['./product-reviews.component.css'],
})
export class ProductReviewsComponent implements OnChanges, OnDestroy {
  @Input() productId!: number;
  @Output() reviewsLoaded = new EventEmitter<number>();

  reviews: GetProductReviewDto[] = [];
  averageRating = 0;
  totalReviews = 0;
  loading = false;
  error: string | null = null;

  reactionCounts: Record<number, ReactionCountByType> = {};
  reacting: Record<number, boolean> = {};

  private sub = new Subscription();

  constructor(
    private reviewsService: ReviewsService,
    private reactionsService: ReactionsService,
    private authService: AuthService,
  ) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['productId'] && this.productId > 0) {
      this.load();
    }
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get isLoggedIn(): boolean {
    return !!this.authService.getUserIdFromToken();
  }

  getReactionCount(reviewId: number, type: string): number {
    return this.reactionCounts[reviewId]?.[type] ?? 0;
  }

  react(reviewId: number, type: string): void {
    const userId = this.authService.getUserIdFromToken();
    if (!userId || this.reacting[reviewId]) return;

    this.reacting[reviewId] = true;
    this.sub.add(
      this.reactionsService.create({ userId, feedbackId: reviewId, reactionType: type }).subscribe({
        next: () => {
          if (!this.reactionCounts[reviewId]) this.reactionCounts[reviewId] = {};
          this.reactionCounts[reviewId][type] = (this.reactionCounts[reviewId][type] ?? 0) + 1;
          this.reacting[reviewId] = false;
        },
        error: () => {
          this.reacting[reviewId] = false;
        },
      })
    );
  }

  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString();
  }

  private load(): void {
    this.loading = true;
    this.error = null;

    this.sub.add(
      forkJoin({
        reviews: this.reviewsService.getByProduct(this.productId),
        rating: this.reviewsService.getAverageRatingByProduct(this.productId),
      }).subscribe({
        next: ({ reviews, rating }) => {
          this.reviews = reviews;
          this.averageRating = rating.averageRating;
          this.totalReviews = rating.totalReviews;
          this.loading = false;
          this.reviewsLoaded.emit(this.totalReviews);
          this.loadReactionCounts(reviews);
        },
        error: (err: any) => {
          this.error = err?.error?.message ?? 'Failed to load reviews.';
          this.loading = false;
        },
      })
    );
  }

  private loadReactionCounts(reviews: GetProductReviewDto[]): void {
    if (!reviews.length) return;

    const requests: Record<string, Observable<ReactionCountByType>> = {};
    reviews.forEach(r => {
      requests[r.reviewId] = this.reactionsService.getCountByType(r.reviewId);
    });

    this.sub.add(
      forkJoin(requests).subscribe({
        next: (counts: Record<string, ReactionCountByType>) => {
          this.reactionCounts = {};
          Object.keys(counts).forEach(id => {
            this.reactionCounts[Number(id)] = counts[id];
          });
        },
        error: () => {},
      })
    );
  }
}

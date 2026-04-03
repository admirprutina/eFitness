import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ReviewsApiService } from '../../../api-services/reviews/reviews-api.service';
import { GetProductReviewDto, GetAverageRatingDto } from '../../../api-services/reviews/reviews-api.model';

@Injectable({ providedIn: 'root' })
export class ReviewsService {
  constructor(private api: ReviewsApiService) {}

  getByProduct(productId: number): Observable<GetProductReviewDto[]> {
    return this.api.getByProduct(productId);
  }

  getAverageRatingByProduct(productId: number): Observable<GetAverageRatingDto> {
    return this.api.getAverageRatingByProduct(productId);
  }
}

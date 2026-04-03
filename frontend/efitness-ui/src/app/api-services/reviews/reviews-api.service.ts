import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetProductReviewDto, GetAverageRatingDto } from './reviews-api.model';

@Injectable()
export class ReviewsApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/reviews`;

  constructor(private http: HttpClient) {}

  getByProduct(productId: number): Observable<GetProductReviewDto[]> {
    return this.http.get<GetProductReviewDto[]>(`${this.baseUrl}/product/${productId}`);
  }

  getAverageRatingByProduct(productId: number): Observable<GetAverageRatingDto> {
    return this.http.get<GetAverageRatingDto>(`${this.baseUrl}/product/${productId}/average-rating`);
  }
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateReactionRequest, CreateReactionDto, ReactionCountByType } from './reactions-api.model';

@Injectable()
export class ReactionsApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/reactions`;

  constructor(private http: HttpClient) {}

  create(body: CreateReactionRequest): Observable<CreateReactionDto> {
    return this.http.post<CreateReactionDto>(this.baseUrl, body);
  }

  getCountByType(feedbackId: number): Observable<ReactionCountByType> {
    return this.http.get<ReactionCountByType>(`${this.baseUrl}/feedback/${feedbackId}/count-by-type`);
  }

  delete(reactionId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${reactionId}`);
  }
}

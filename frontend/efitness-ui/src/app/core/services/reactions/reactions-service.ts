import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ReactionsApiService } from '../../../api-services/reactions/reactions-api.service';
import { CreateReactionRequest, CreateReactionDto, ReactionCountByType } from '../../../api-services/reactions/reactions-api.model';

@Injectable({ providedIn: 'root' })
export class ReactionsService {
  constructor(private api: ReactionsApiService) {}

  create(body: CreateReactionRequest): Observable<CreateReactionDto> {
    return this.api.create(body);
  }

  getCountByType(feedbackId: number): Observable<ReactionCountByType> {
    return this.api.getCountByType(feedbackId);
  }

  delete(reactionId: number): Observable<void> {
    return this.api.delete(reactionId);
  }
}

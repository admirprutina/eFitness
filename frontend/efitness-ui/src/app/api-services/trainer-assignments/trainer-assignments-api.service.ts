import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  TrainerAssignmentTrainerListItem,
  TrainerMemberListItem,
  AvailableMemberForAssignmentItem,
  PageResult,
  GetTrainersForAssignmentsParams,
  CreateTrainerAssignmentRequest,
} from './trainer-assignments-api.model';

@Injectable({
  providedIn: 'root',
})
export class TrainerAssignmentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/TrainerAssignments`;

  constructor(private http: HttpClient) {}

  getTrainers(
    paramsObj: GetTrainersForAssignmentsParams = {}
  ): Observable<PageResult<TrainerAssignmentTrainerListItem[]>> {
    let params = new HttpParams();

    const search = paramsObj.search?.trim();
    if (search) params = params.set('search', search);

    if (paramsObj.sortBy) params = params.set('sortBy', paramsObj.sortBy);
    if (paramsObj.sortDir) params = params.set('sortDir', paramsObj.sortDir);

    const page = paramsObj.page ?? 1;
    const pageSize = paramsObj.pageSize ?? 10;

    params = params.set('Paging.Page', page);
    params = params.set('Paging.PageSize', pageSize);

    return this.http.get<PageResult<TrainerAssignmentTrainerListItem[]>>(
      `${this.baseUrl}/trainers`,
      { params }
    );
  }

  getTrainerMembers(trainerId: number): Observable<TrainerMemberListItem[]> {
    return this.http.get<TrainerMemberListItem[]>(
      `${this.baseUrl}/trainer/${trainerId}/members`
    );
  }

  getAvailableMembers(): Observable<AvailableMemberForAssignmentItem[]> {
    return this.http.get<AvailableMemberForAssignmentItem[]>(
      `${this.baseUrl}/available-members`
    );
  }

  createAssignment(
    body: CreateTrainerAssignmentRequest
  ): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, body);
  }

  deleteAssignment(assignmentId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${assignmentId}`);
  }
}
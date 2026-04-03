import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import {
  PageResult,
  TrainingPlanListItem,
  GetTrainingPlansParams,
  TrainingPlanDetailsDto,
  CreateTrainingPlanRequest,
  UpdateTrainingPlanRequest,
  MemberLookupDto,
  TrainingSessionLookupDto,
  MemberTrainingPlanListItem,
  GetMemberTrainingPlansParams,
  MemberTrainingPlanDetailsDto,
} from './training-plans-api.models';

@Injectable()
export class TrainingPlansApiService {
  private readonly baseUrl = `${environment.apiUrl}/TrainingPlans`;
  private readonly memberBaseUrl = `${environment.apiUrl}/member/training-plans`;

  constructor(private http: HttpClient) {}

  getTrainingPlans(paramsObj: GetTrainingPlansParams = {}): Observable<PageResult<TrainingPlanListItem[]>> {
    let params = new HttpParams();

    const search = paramsObj.search?.trim();
    if (search) params = params.set('search', search);

    if (paramsObj.memberId != null) params = params.set('memberId', paramsObj.memberId);
    if (paramsObj.sessionId != null) params = params.set('sessionId', paramsObj.sessionId);

    if (paramsObj.minDurationDays != null) params = params.set('minDurationDays', paramsObj.minDurationDays);
    if (paramsObj.maxDurationDays != null) params = params.set('maxDurationDays', paramsObj.maxDurationDays);

    if (paramsObj.sortBy) params = params.set('sortBy', paramsObj.sortBy);
    if (paramsObj.sortDir) params = params.set('sortDir', paramsObj.sortDir);

    const page = paramsObj.page ?? 1;
    const pageSize = paramsObj.pageSize ?? 10;

    params = params.set('Paging.Page', page);
    params = params.set('Paging.PageSize', pageSize);

    return this.http.get<PageResult<TrainingPlanListItem[]>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<TrainingPlanDetailsDto> {
    return this.http.get<TrainingPlanDetailsDto>(`${this.baseUrl}/${id}`);
  }

  createTrainingPlan(body: CreateTrainingPlanRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, body);
  }

  updateTrainingPlan(id: number, body: UpdateTrainingPlanRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, body);
  }

  deleteTrainingPlan(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getMembersLookup(): Observable<MemberLookupDto[]> {
    return this.http.get<MemberLookupDto[]>(`${environment.apiUrl}/Members/lookup`);
  }

  getTrainingSessionsLookup(): Observable<TrainingSessionLookupDto[]> {
    return this.http.get<TrainingSessionLookupDto[]>(`${environment.apiUrl}/TrainingSessions`);
  }

  getMemberTrainingPlans(
    paramsObj: GetMemberTrainingPlansParams = {}
  ): Observable<PageResult<MemberTrainingPlanListItem[]>> {
    let params = new HttpParams();

    const search = paramsObj.search?.trim();
    if (search) params = params.set('search', search);

    const page = paramsObj.page ?? 1;
    const pageSize = paramsObj.pageSize ?? 10;

    params = params.set('Paging.Page', page);
    params = params.set('Paging.PageSize', pageSize);

    return this.http.get<PageResult<MemberTrainingPlanListItem[]>>(this.memberBaseUrl, { params });
  }

  getMemberTrainingPlanById(id: number): Observable<MemberTrainingPlanDetailsDto> {
    return this.http.get<MemberTrainingPlanDetailsDto>(`${this.memberBaseUrl}/${id}`);
  }
}
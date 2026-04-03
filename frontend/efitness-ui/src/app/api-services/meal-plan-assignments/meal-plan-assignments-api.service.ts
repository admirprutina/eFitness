import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  MealPlanAssignmentListItem,
  MealPlanForAssignment,
  MemberForAssignment,
  PageResult,
  GetMealPlanAssignmentsParams,
  CreateMealPlanAssignmentRequest,
} from './meal-plan-assignments-api.model';

@Injectable({
  providedIn: 'root',
})
export class MealPlanAssignmentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/MealPlanAssignments`;

  constructor(private readonly http: HttpClient) {}

  getAssignments(
    paramsObj: GetMealPlanAssignmentsParams = {}
  ): Observable<PageResult<MealPlanAssignmentListItem[]>> {
    let params = new HttpParams();

    const search = paramsObj.search?.trim();
    if (search) params = params.set('search', search);
    if (paramsObj.status) params = params.set('status', paramsObj.status);
    if (paramsObj.memberId != null) params = params.set('memberId', paramsObj.memberId);
    if (paramsObj.sortBy) params = params.set('sortBy', paramsObj.sortBy);
    if (paramsObj.sortDir) params = params.set('sortDir', paramsObj.sortDir);

    params = params.set('Paging.Page', paramsObj.page ?? 1);
    params = params.set('Paging.PageSize', paramsObj.pageSize ?? 10);

    return this.http.get<PageResult<MealPlanAssignmentListItem[]>>(this.baseUrl, { params });
  }

  getMealPlans(): Observable<MealPlanForAssignment[]> {
    return this.http.get<MealPlanForAssignment[]>(`${this.baseUrl}/meal-plans`);
  }

  getMembers(): Observable<MemberForAssignment[]> {
    return this.http.get<MemberForAssignment[]>(`${this.baseUrl}/members`);
  }

  createAssignment(body: CreateMealPlanAssignmentRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, body);
  }

  deleteAssignment(assignmentId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${assignmentId}`);
  }
}

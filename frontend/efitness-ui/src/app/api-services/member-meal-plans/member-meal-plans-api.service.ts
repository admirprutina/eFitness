import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  MemberMealPlanListItem,
  MemberMealPlanDetailsDto,
  PageResult,
  GetMemberMealPlansParams,
} from './member-meal-plans-api.models';

@Injectable({
  providedIn: 'root',
})
export class MemberMealPlansApiService {
  private readonly baseUrl = `${environment.apiUrl}/member/meal-plans`;

  constructor(private readonly http: HttpClient) {}

  getMealPlans(
    paramsObj: GetMemberMealPlansParams = {}
  ): Observable<PageResult<MemberMealPlanListItem[]>> {
    let params = new HttpParams();

    const search = paramsObj.search?.trim();
    if (search) params = params.set('search', search);
    if (paramsObj.status) params = params.set('status', paramsObj.status);
    if (paramsObj.assignedFrom) params = params.set('assignedFrom', paramsObj.assignedFrom);
    if (paramsObj.sortBy) params = params.set('sortBy', paramsObj.sortBy);
    if (paramsObj.sortDir) params = params.set('sortDir', paramsObj.sortDir);

    params = params.set('Paging.Page', paramsObj.page ?? 1);
    params = params.set('Paging.PageSize', paramsObj.pageSize ?? 6);

    return this.http.get<PageResult<MemberMealPlanListItem[]>>(this.baseUrl, { params });
  }

  getMealPlanById(id: number): Observable<MemberMealPlanDetailsDto> {
    return this.http.get<MemberMealPlanDetailsDto>(`${this.baseUrl}/${id}`);
  }
}

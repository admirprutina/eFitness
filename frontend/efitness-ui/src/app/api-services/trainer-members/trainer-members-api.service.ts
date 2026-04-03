import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import {
  GetMyTrainerMembersParams,
  PageResult,
  TrainerMemberDetailsDto,
  TrainerMemberListItemDto,
} from './trainer-members-api.models';

@Injectable({ providedIn: 'root' })
export class TrainerMembersApiService {
  private readonly baseUrl = `${environment.apiUrl}/TrainerMembers`;

  constructor(private http: HttpClient) {}

  getMyMembers(
    params: GetMyTrainerMembersParams = {}
  ): Observable<PageResult<TrainerMemberListItemDto[]>> {
    let httpParams = new HttpParams();

    if (params.search) {
      httpParams = httpParams.set('search', params.search);
    }

    if (params.page != null) {
      httpParams = httpParams.set('paging.page', params.page);
    }

    if (params.pageSize != null) {
      httpParams = httpParams.set('paging.pageSize', params.pageSize);
    }

    return this.http.get<PageResult<TrainerMemberListItemDto[]>>(
      `${this.baseUrl}`,
      { params: httpParams }
    );
  }

  getMyMemberDetails(memberId: number): Observable<TrainerMemberDetailsDto> {
    return this.http.get<TrainerMemberDetailsDto>(
      `${this.baseUrl}/${memberId}`
    );
  }
}
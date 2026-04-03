import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AdminSupportRequestListItemDto,
  CreateSupportReplyDto,
  CreateSupportReplyResponse,
  CreateSupportRequestDto,
  CreateSupportRequestResponse,
  GetAllSupportRequestsParams,
  GetMySupportRequestsParams,
  PageResult,
  SupportRequestDetailsDto,
  SupportRequestListItemDto,
  UpdateSupportRequestStatusDto,
} from './support-api.models';

@Injectable({ providedIn: 'root' })
export class SupportApiService {
  private readonly baseUrl = `${environment.apiUrl}/SupportRequests`;

  constructor(private http: HttpClient) {}

  getMy(
    params: GetMySupportRequestsParams = {}
  ): Observable<PageResult<SupportRequestListItemDto[]>> {
    let httpParams = new HttpParams();

    if (params.status) {
      httpParams = httpParams.set('status', params.status);
    }

    if (params.search) {
      httpParams = httpParams.set('search', params.search);
    }

    if (params.fromDate) {
      httpParams = httpParams.set('fromDate', params.fromDate);
    }

    if (params.toDate) {
      httpParams = httpParams.set('toDate', params.toDate);
    }

    if (params.hasReplies != null) {
      httpParams = httpParams.set('hasReplies', params.hasReplies);
    }

    if (params.page != null) {
      httpParams = httpParams.set('paging.page', params.page);
    }

    if (params.pageSize != null) {
      httpParams = httpParams.set('paging.pageSize', params.pageSize);
    }

    return this.http.get<PageResult<SupportRequestListItemDto[]>>(
      `${this.baseUrl}/my`,
      { params: httpParams }
    );
  }

  getAll(
    params: GetAllSupportRequestsParams = {}
  ): Observable<PageResult<AdminSupportRequestListItemDto[]>> {
    let httpParams = new HttpParams();

    if (params.status) {
      httpParams = httpParams.set('status', params.status);
    }

    if (params.search) {
      httpParams = httpParams.set('search', params.search);
    }

    if (params.createdByUserId != null) {
      httpParams = httpParams.set('createdByUserId', params.createdByUserId);
    }

    if (params.fromDate) {
      httpParams = httpParams.set('fromDate', params.fromDate);
    }

    if (params.toDate) {
      httpParams = httpParams.set('toDate', params.toDate);
    }

    if (params.page != null) {
      httpParams = httpParams.set('paging.page', params.page);
    }

    if (params.pageSize != null) {
      httpParams = httpParams.set('paging.pageSize', params.pageSize);
    }

    return this.http.get<PageResult<AdminSupportRequestListItemDto[]>>(
      `${this.baseUrl}/all`,
      { params: httpParams }
    );
  }

  getById(id: number): Observable<SupportRequestDetailsDto> {
    return this.http.get<SupportRequestDetailsDto>(`${this.baseUrl}/${id}`);
  }

  create(
    body: CreateSupportRequestDto
  ): Observable<CreateSupportRequestResponse> {
    return this.http.post<CreateSupportRequestResponse>(this.baseUrl, body);
  }

  createReply(
    supportRequestId: number,
    body: CreateSupportReplyDto
  ): Observable<CreateSupportReplyResponse> {
    return this.http.post<CreateSupportReplyResponse>(
      `${this.baseUrl}/${supportRequestId}/replies`,
      body
    );
  }

  updateStatus(
    supportRequestId: number,
    body: UpdateSupportRequestStatusDto
  ): Observable<void> {
    return this.http.put<void>(
      `${this.baseUrl}/${supportRequestId}/status`,
      {
        supportRequestId,
        status: body.status,
      }
    );
  }
}
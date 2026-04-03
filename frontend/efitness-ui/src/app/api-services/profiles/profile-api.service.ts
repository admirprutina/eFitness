import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  MyProfileDto,
  UpdateAdminProfileRequest,
  UpdateMemberProfileRequest,
  UpdateMyProfileRequest,
  UpdateTrainerProfileRequest,
} from './profile-api.models';

@Injectable({ providedIn: 'root' })
export class ProfileApiService {
  private readonly baseUrl = `${environment.authApiUrl}/profile`;

  constructor(private http: HttpClient) {}

  getMyProfile(): Observable<MyProfileDto> {
    return this.http.get<MyProfileDto>(`${this.baseUrl}/me`);
  }

  updateMyProfile(payload: UpdateMyProfileRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }

  updateMemberProfile(payload: UpdateMemberProfileRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }

  updateTrainerProfile(payload: UpdateTrainerProfileRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }

  updateAdminProfile(payload: UpdateAdminProfileRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }
}
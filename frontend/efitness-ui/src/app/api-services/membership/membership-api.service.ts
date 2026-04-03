import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Membership } from './membership-api.model';

@Injectable()
export class MembershipApiService {
  private readonly baseUrl = `${environment.apiUrl}/memberships`;

  constructor(private http: HttpClient) {}

  getMemberships(): Observable<Membership[]> {
    return this.http.get<Membership[]>(this.baseUrl);
  }
}

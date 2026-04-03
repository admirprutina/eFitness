import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { MembershipApiService } from '../../../api-services/membership/membership-api.service';
import { Membership } from '../../../api-services/membership/membership-api.model';

@Injectable({ providedIn: 'root' })
export class MembershipService {
  constructor(private api: MembershipApiService) {}

  getMemberships(): Observable<Membership[]> {
    return this.api.getMemberships();
  }
}

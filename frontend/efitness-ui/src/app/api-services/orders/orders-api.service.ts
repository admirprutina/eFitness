import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { OrderDetailDto, OrderListItem } from './orders-api.model';

export interface PageResult<T> {
  total: number;
  items: T[];
}

@Injectable({ providedIn: 'root' })
export class OrdersApiService {
  private readonly baseUrl = `${environment.apiUrl}/Orders`;

  constructor(private http: HttpClient) {}

  getOrders(memberId: number, page = 1, pageSize = 10): Observable<PageResult<OrderListItem>> {
    const params = new HttpParams()
      .set('MemberId', memberId)
      .set('Paging.PageNumber', page)
      .set('Paging.PageSize', pageSize);
    return this.http.get<PageResult<OrderListItem>>(this.baseUrl, { params });
  }

  getById(orderId: number): Observable<OrderDetailDto> {
    return this.http.get<OrderDetailDto>(`${this.baseUrl}/${orderId}`);
  }
}

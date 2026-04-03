import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AddToCartRequest, CartDto, CheckoutRequest, CheckoutResultDto } from './cart-api.model';

@Injectable({ providedIn: 'root' })
export class CartApiService {
  private readonly cartUrl = `${environment.apiUrl}/cart`;
  private readonly checkoutUrl = `${environment.apiUrl}/checkout`;

  constructor(private http: HttpClient) {}

  getCart(memberId: number): Observable<CartDto> {
    return this.http.get<CartDto>(`${this.cartUrl}/${memberId}`);
  }

  addToCart(memberId: number, request: AddToCartRequest): Observable<void> {
    return this.http.post<void>(`${this.cartUrl}/${memberId}/items`, request);
  }

  updateItem(memberId: number, productId: number, quantity: number): Observable<void> {
    return this.http.put<void>(`${this.cartUrl}/${memberId}/items/${productId}`, { quantity });
  }

  removeItem(memberId: number, productId: number): Observable<void> {
    return this.http.delete<void>(`${this.cartUrl}/${memberId}/items/${productId}`);
  }

  clearCart(memberId: number): Observable<void> {
    return this.http.delete<void>(`${this.cartUrl}/${memberId}`);
  }

  checkout(request: CheckoutRequest): Observable<CheckoutResultDto> {
    return this.http.post<CheckoutResultDto>(this.checkoutUrl, request);
  }
}

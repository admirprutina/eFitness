import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { CartApiService } from '../../../api-services/cart/cart-api.service';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly count$ = new BehaviorSubject<number>(0);

  constructor(private cartApi: CartApiService) {}

  getCount(): Observable<number> {
    return this.count$.asObservable();
  }

  setCount(count: number): void {
    this.count$.next(count);
  }

  refreshCount(memberId: number): void {
    this.cartApi.getCart(memberId).subscribe({
      next: cart => this.count$.next(cart.items.length),
      error: () => {}
    });
  }
}

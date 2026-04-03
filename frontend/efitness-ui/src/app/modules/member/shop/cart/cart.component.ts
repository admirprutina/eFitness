import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { CartApiService } from '../../../../api-services/cart/cart-api.service';
import { CartDto, CartItemDto } from '../../../../api-services/cart/cart-api.model';
import { CartService } from '../../../../core/services/cart/cart.service';
import { AuthService } from '../../../../core/services/auth/auth-service';
import { ToastService } from '../../../../core/services/ui/toast.service';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-cart',
  standalone: false,
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.css'],
})
export class CartComponent implements OnInit, OnDestroy {
  cart: CartDto | null = null;
  loading = true;
  error: string | null = null;

  private memberId: number | null = null;
  private sub = new Subscription();

  constructor(
    private cartApi: CartApiService,
    private cartService: CartService,
    private authService: AuthService,
    private toast: ToastService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.memberId = this.authService.getMemberId();
    if (!this.memberId) {
      this.error = 'Member ID not found. Please log in again.';
      this.loading = false;
      return;
    }
    this.loadCart();
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  loadCart(): void {
    this.loading = true;
    this.sub.add(
      this.cartApi.getCart(this.memberId!).subscribe({
        next: cart => {
          this.cart = cart;
          this.cartService.setCount(cart.items.length);
          this.loading = false;
        },
        error: () => {
          this.error = 'Failed to load cart.';
          this.loading = false;
        },
      })
    );
  }

  updateQty(item: CartItemDto, qty: number): void {
    if (qty < 1 || qty > item.availableStock) return;
    this.sub.add(
      this.cartApi.updateItem(this.memberId!, item.productId, qty).subscribe({
        next: () => this.loadCart(),
        error: () => this.toast.show('Error', 'Failed to update quantity.', 'error'),
      })
    );
  }

  removeItem(item: CartItemDto): void {
    this.sub.add(
      this.cartApi.removeItem(this.memberId!, item.productId).subscribe({
        next: () => {
          this.toast.show('Removed', `${item.productName} removed from cart.`, 'info');
          this.loadCart();
        },
        error: () => this.toast.show('Error', 'Failed to remove item.', 'error'),
      })
    );
  }

  clearCart(): void {
    if (!confirm('Clear all items from your cart?')) return;
    this.sub.add(
      this.cartApi.clearCart(this.memberId!).subscribe({
        next: () => {
          this.cart = null;
          this.cartService.setCount(0);
          this.toast.show('Cart Cleared', 'All items have been removed.', 'info');
        },
        error: () => this.toast.show('Error', 'Failed to clear cart.', 'error'),
      })
    );
  }

  proceedToCheckout(): void {
    this.router.navigate(['/member/shop/checkout']);
  }

  continueShopping(): void {
    this.router.navigate(['/member/shop/products']);
  }

  imageUrl(relativePath?: string | null): string {
    if (!relativePath) return '';
    if (relativePath.startsWith('http')) return relativePath;
    return `${environment.apiUrl.replace(/\/$/, '')}/${relativePath.replace(/^\//, '')}`;
  }
}

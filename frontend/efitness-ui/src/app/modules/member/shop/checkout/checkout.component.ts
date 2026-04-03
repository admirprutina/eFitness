import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { CartApiService } from '../../../../api-services/cart/cart-api.service';
import { CartDto } from '../../../../api-services/cart/cart-api.model';
import { CartService } from '../../../../core/services/cart/cart.service';
import { AuthService } from '../../../../core/services/auth/auth-service';
import { ToastService } from '../../../../core/services/ui/toast.service';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-checkout',
  standalone: false,
  templateUrl: './checkout.component.html',
  styleUrls: ['./checkout.component.css'],
})
export class CheckoutComponent implements OnInit, OnDestroy {
  currentStep = 1;
  cart: CartDto | null = null;
  loading = true;
  isPlacingOrder = false;
  error: string | null = null;

  paymentMethod = 'credit_card';
  notes = '';
  confirmedOrderId: number | null = null;
  confirmedTotal: number | null = null;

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
      this.router.navigate(['/member/shop/cart']);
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
          if (!cart || cart.items.length === 0) {
            this.router.navigate(['/member/shop/cart']);
            return;
          }
          this.cart = cart;
          this.loading = false;
        },
        error: () => {
          this.error = 'Failed to load cart.';
          this.loading = false;
        },
      })
    );
  }

  nextStep(): void {
    if (this.currentStep < 2) this.currentStep++;
  }

  prevStep(): void {
    if (this.currentStep > 1) this.currentStep--;
  }

  placeOrder(): void {
    if (!this.memberId || !this.cart) return;

    this.isPlacingOrder = true;
    this.sub.add(
      this.cartApi.checkout({
        memberId: this.memberId,
        paymentMethod: this.paymentMethod,
        notes: this.notes || null,
      }).subscribe({
        next: result => {
          this.confirmedOrderId = result.orderId;
          this.confirmedTotal = result.totalPrice;
          this.cartService.setCount(0);
          this.currentStep = 3;
          this.isPlacingOrder = false;
          this.toast.show('Order Placed!', `Order #${result.orderId} placed successfully.`, 'success');
        },
        error: err => {
          const msg = err?.error?.error ?? err?.error?.title ?? 'Failed to place order. Please try again.';
          this.toast.show('Order Failed', msg, 'error');
          this.isPlacingOrder = false;
        },
      })
    );
  }

  viewOrders(): void {
    this.router.navigate(['/member/shop/orders']);
  }

  backToCart(): void {
    this.router.navigate(['/member/shop/cart']);
  }

  continueShopping(): void {
    this.router.navigate(['/member/shop/products']);
  }

  imageUrl(relativePath?: string | null): string {
    if (!relativePath) return '';
    if (relativePath.startsWith('http')) return relativePath;
    return `${environment.apiUrl.replace(/\/$/, '')}/${relativePath.replace(/^\//, '')}`;
  }

  paymentLabel(value: string): string {
    const map: Record<string, string> = {
      credit_card: 'Credit Card',
      paypal: 'PayPal',
      cash: 'Cash on Delivery',
    };
    return map[value] ?? value;
  }
}

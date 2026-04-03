import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { OrdersApiService } from '../../../../api-services/orders/orders-api.service';
import { OrderDetailDto, OrderListItem } from '../../../../api-services/orders/orders-api.model';
import { AuthService } from '../../../../core/services/auth/auth-service';

@Component({
  selector: 'app-member-orders',
  standalone: false,
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.css'],
})
export class MemberOrdersComponent implements OnInit, OnDestroy {
  orders: OrderListItem[] = [];
  total = 0;
  page = 1;
  pageSize = 10;
  loading = true;
  error: string | null = null;

  expandedOrderId: number | null = null;
  loadingDetail = false;
  orderDetail: OrderDetailDto | null = null;

  private memberId: number | null = null;
  private sub = new Subscription();

  constructor(
    private ordersApi: OrdersApiService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.memberId = this.authService.getMemberId();
    if (!this.memberId) {
      this.error = 'Member ID not found.';
      this.loading = false;
      return;
    }
    this.loadOrders();
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  loadOrders(): void {
    this.loading = true;
    this.sub.add(
      this.ordersApi.getOrders(this.memberId!, this.page, this.pageSize).subscribe({
        next: result => {
          this.orders = result.items;
          this.total = result.total;
          this.loading = false;
        },
        error: () => {
          this.error = 'Failed to load orders.';
          this.loading = false;
        },
      })
    );
  }

  toggleDetail(orderId: number): void {
    if (this.expandedOrderId === orderId) {
      this.expandedOrderId = null;
      this.orderDetail = null;
      return;
    }
    this.expandedOrderId = orderId;
    this.orderDetail = null;
    this.loadingDetail = true;
    this.sub.add(
      this.ordersApi.getById(orderId).subscribe({
        next: detail => {
          this.orderDetail = detail;
          this.loadingDetail = false;
        },
        error: () => {
          this.loadingDetail = false;
        },
      })
    );
  }

  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString();
  }

  getStatusClass(status: string): string {
    const s = status.toLowerCase();
    if (s === 'completed' || s === 'delivered') return 'badge badge-success';
    if (s === 'cancelled') return 'badge badge-cancelled';
    if (s === 'processing') return 'badge badge-processing';
    return 'badge badge-pending';
  }

  continueShopping(): void {
    this.router.navigate(['/member/shop/products']);
  }

  get totalPages(): number {
    return Math.ceil(this.total / this.pageSize);
  }

  prevPage(): void {
    if (this.page > 1) { this.page--; this.loadOrders(); }
  }

  nextPage(): void {
    if (this.page < this.totalPages) { this.page++; this.loadOrders(); }
  }
}

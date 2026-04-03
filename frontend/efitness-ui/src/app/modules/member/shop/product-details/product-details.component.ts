import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';

import { ProductsApiService } from '../../../../api-services/products/products-api.service';
import {
  ProductDetailsDto,
  ProductImageItem,
} from '../../../../api-services/products/products-api.model';
import { CartApiService } from '../../../../api-services/cart/cart-api.service';
import { CartService } from '../../../../core/services/cart/cart.service';
import { AuthService } from '../../../../core/services/auth/auth-service';
import { ToastService } from '../../../../core/services/ui/toast.service';

import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-shop-product-details',
  standalone: false,
  templateUrl: './product-details.component.html',
  styleUrls: ['./product-details.component.css'],
})
export class ShopProductDetailsComponent implements OnInit, OnDestroy {
  loading = true;
  error: string | null = null;

  product: ProductDetailsDto | null = null;
  private id: number | null = null;

  selectedImage: ProductImageItem | null = null;

  isZoomOpen = false;
  zoomImageUrl: string | null = null;

  addingToCart = false;
  quantity = 1;

  private sub = new Subscription();

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private readonly productsService: ProductsApiService,
    private readonly cartApi: CartApiService,
    private readonly cartService: CartService,
    private readonly authService: AuthService,
    private readonly toast: ToastService
  ) {}

  ngOnInit(): void {
    this.sub.add(
      this.route.paramMap.subscribe((pm) => {
        const idStr = pm.get('id');
        const id = idStr ? Number(idStr) : NaN;

        if (!id || Number.isNaN(id)) {
          this.loading = false;
          this.error = 'Invalid product id.';
          return;
        }

        this.id = id;
        this.load();
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  back(): void {
    this.router.navigate(['/member/shop/products']);
  }

  retry(): void {
    if (this.loading) return;
    this.load();
  }

  get images(): ProductImageItem[] {
    return this.product?.images ?? [];
  }

  get primaryImage(): ProductImageItem | null {
    const imgs = this.images;
    if (!imgs.length) return null;
    return imgs.find((x) => x.isPrimary) ?? imgs[0];
  }

  selectImage(img: ProductImageItem): void {
    this.selectedImage = img;
  }

  openZoom(img?: ProductImageItem | null): void {
    const target = img ?? this.selectedImage ?? this.primaryImage;
    if (!target) return;

    this.zoomImageUrl = this.imageUrl(target.relativePath);
    this.isZoomOpen = true;
  }

  closeZoom(): void {
    this.isZoomOpen = false;
    this.zoomImageUrl = null;
  }

  imageUrl(relativePath?: string | null): string {
    if (!relativePath) return '';
    if (relativePath.startsWith('http')) return relativePath;

    const base = environment.apiUrl.replace(/\/$/, '');
    const path = relativePath.replace(/^\//, '');
    return `${base}/${path}`;
  }

  get inStock(): boolean {
    return (this.product?.quantity ?? 0) > 0;
  }

  addToCart(): void {
    const memberId = this.authService.getMemberId();
    if (!memberId) {
      this.toast.show('Not logged in', 'Please log in to add items to your cart.', 'warning');
      return;
    }
    if (!this.product || !this.inStock) return;

    this.addingToCart = true;
    this.sub.add(
      this.cartApi.addToCart(memberId, { productId: this.product.id, quantity: this.quantity }).subscribe({
        next: () => {
          this.cartService.refreshCount(memberId);
          this.toast.show('Added to Cart', `${this.product!.name} added to your cart.`, 'success');
          this.addingToCart = false;
        },
        error: (err: any) => {
          this.toast.show('Error', err?.error?.error ?? 'Could not add to cart.', 'error');
          this.addingToCart = false;
        },
      })
    );
  }

  private load(): void {
    if (this.id == null) return;

    this.loading = true;
    this.error = null;
    this.product = null;
    this.selectedImage = null; 

    this.productsService.getById(this.id).subscribe({
      next: (res: ProductDetailsDto) => {
        this.product = res ?? null;

        this.selectedImage = this.primaryImage;

        this.loading = false;
      },
      error: (err: any) => {
        this.loading = false;
        this.error = err?.error?.message ?? 'Failed to load product.';
      },
    });
  }
}
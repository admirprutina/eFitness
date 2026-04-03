import {
  Component,
  OnDestroy,
  OnInit,
  AfterViewInit,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../../../../environments/environment';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { ProductsApiService } from '../../../../api-services/products/products-api.service';
import { ProductListItem, PageResult } from '../../../../api-services/products/products-api.model';

type SortBy = 'name' | 'price' | 'quantity';
type SortDir = 'asc' | 'desc';

type FilterSnapshot = {
  search: string;
  minPrice: number | null;
  maxPrice: number | null;
  inStockOnly: boolean;
};

@Component({
  selector: 'app-member-shop-products',
  standalone: false,
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.css'],
})
export class ShopProductsComponent implements OnInit, AfterViewInit, OnDestroy {
  items: ProductListItem[] = [];
  total = 0;

  loading = true;
  loadError: string | null = null;

  search = '';
  minPrice: number | null = null;
  maxPrice: number | null = null;
  inStockOnly = false;

  sortBy: SortBy = 'name';
  sortDir: SortDir = 'asc';

  page = 1;
  pageSize = 12;

  pageSizeOptions = [
  { label: '6', value: 6 },
  { label: '12', value: 12 },
  { label: '24', value: 24 }
];

  @ViewChild('sentinel', { static: false }) sentinel?: ElementRef<HTMLElement>;

  private io?: IntersectionObserver;
  private scrollRootEl: HTMLElement | null = null;
  private isAppending = false;

  private filtersChanged$ = new Subject<FilterSnapshot>();
  private sub = new Subscription();
  private lastAppliedKey = '';

  constructor(private productsService: ProductsApiService, private router: Router) {}

  ngOnInit(): void {
    this.loadProducts(false);

    this.sub.add(
      this.filtersChanged$
        .pipe(
          debounceTime(300),
          distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
        )
        .subscribe(() => {
          const min = this.minPrice ?? null;
          const max = this.maxPrice ?? null;
          if (min !== null && max !== null && min > max) return;

          this.page = 1;
          this.loadProducts(false);
        })
    );
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.initObserver();
    });
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
    this.io?.disconnect();
  }

  get busy(): boolean {
    return this.loading || this.isAppending;
  }

  get totalPages(): number {
    const pages = Math.ceil((this.total ?? 0) / this.pageSize);
    return Math.max(1, pages);
  }

  retry(): void {
    if (this.loading) return;
    this.loadProducts(false);
  }

  onFiltersChanged(): void {
    const snap: FilterSnapshot = {
      search: (this.search ?? '').trim(),
      minPrice: this.minPrice ?? null,
      maxPrice: this.maxPrice ?? null,
      inStockOnly: !!this.inStockOnly,
    };
    this.filtersChanged$.next(snap);
  }

  clearFilters(): void {
    if (this.busy) return;

    this.search = '';
    this.minPrice = null;
    this.maxPrice = null;
    this.inStockOnly = false;

    this.sortBy = 'name';
    this.sortDir = 'asc';

    this.page = 1;
    this.pageSize = 12;

    this.loadProducts(false);
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadProducts(false);
  }

  prevPage(): void {
    if (this.busy) return;
    if (this.page <= 1) return;
    this.page--;
    this.loadProducts(false);
  }

  nextPage(): void {
    if (this.busy) return;
    if (this.page >= this.totalPages) return;
    this.page++;
    this.loadProducts(false);
  }

  imageUrl(relativePath?: string | null): string {
    if (!relativePath) return '';
    if (relativePath.startsWith('http')) return relativePath;

    const base = environment.apiUrl.replace(/\/$/, '');
    const path = relativePath.replace(/^\//, '');
    return `${base}/${path}`;
  }

  open(productId: number): void {
    this.router.navigate(['/member/shop/products', productId]);
  }

  private loadProducts(append: boolean = false): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      minPrice: this.minPrice ?? null,
      maxPrice: this.maxPrice ?? null,
      inStockOnly: this.inStockOnly ? true : false,
      sortBy: this.sortBy,
      sortDir: this.sortDir,
      page: this.page,
      pageSize: this.pageSize,
      append,
    });

    if ((append ? this.isAppending : this.loading) && key === this.lastAppliedKey) return;
    this.lastAppliedKey = key;

    if (!append) this.loading = true;
    else this.isAppending = true;

    this.loadError = null;

    const min = this.minPrice ?? null;
    const max = this.maxPrice ?? null;
    if (min !== null && max !== null && min > max) {
      if (append) this.isAppending = false;
      else this.loading = false;

      this.loadError = 'Min price cannot be greater than Max price.';
      return;
    }

    this.productsService
      .getProducts({
        search: (this.search ?? '').trim() || undefined,
        minPrice: this.minPrice ?? undefined,
        maxPrice: this.maxPrice ?? undefined,
        inStockOnly: this.inStockOnly ? true : undefined,

        sortBy: this.sortBy,
        sortDir: this.sortDir,

        page: this.page,
        pageSize: this.pageSize,
      })
      .subscribe({
        next: (res: PageResult<ProductListItem[]>) => {
          const newItems = res?.items ?? [];
          this.total = res?.total ?? 0;

          if (append) {
            this.items = [...this.items, ...newItems];
            this.isAppending = false;
          } else {
            this.items = newItems;
            this.loading = false;

            this.resetScrollToTop();
          }

          setTimeout(() => this.observeSentinel());
        },
        error: (err: any) => {
          if (append) this.isAppending = false;
          else this.loading = false;

          this.loadError = err?.error?.message ?? 'Failed to load products.';
        },
      });
  }

  private resetScrollToTop(): void {
    if (this.scrollRootEl) {
      this.scrollRootEl.scrollTo({ top: 0 });
    }
  }

  private initObserver(): void {
    if (!this.sentinel?.nativeElement) return;

    this.scrollRootEl = this.findScrollParent(this.sentinel.nativeElement);

    this.io?.disconnect();
    this.io = new IntersectionObserver(
      entries => {
        const entry = entries[0];
        if (!entry?.isIntersecting) return;

        if (this.loading || this.isAppending) return;
        if (this.items.length >= (this.total ?? 0)) return;

        this.page++;
        this.loadProducts(true);
      },
      {
        root: this.scrollRootEl, 
        threshold: 0.1,
        rootMargin: '250px',
      }
    );

    this.observeSentinel();
  }

  private observeSentinel(): void {
    if (!this.io) {
      this.initObserver();
      return;
    }
    const el = this.sentinel?.nativeElement;
    if (!el) return;

    this.io.disconnect();
    this.io.observe(el);
  }

  private findScrollParent(start: HTMLElement): HTMLElement | null {
    let el: HTMLElement | null = start.parentElement;

    while (el) {
      const style = window.getComputedStyle(el);
      const overflowY = style.overflowY;

      const scrollable =
        (overflowY === 'auto' || overflowY === 'scroll') &&
        el.scrollHeight > el.clientHeight;

      if (scrollable) return el;

      el = el.parentElement;
    }

    return null;
  }
}
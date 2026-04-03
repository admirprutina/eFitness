import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import {
  ProductListItem,
  PageResult,
  ProductCategoryDto,
} from '../../../../../api-services/products/products-api.model';
import { ConfirmationDialogData } from '../../../../shared/components/confirmation-dialog/confirmation-dialog.component';
import { ToastService } from '../../../../../core/services/ui/toast.service';

type SortBy = 'name' | 'price' | 'quantity' | 'category';
type SortDir = 'asc' | 'desc';

type FilterSnapshot = {
  search: string;
  categoryId: number | null;
  minPrice: number | null;
  maxPrice: number | null;
  inStockOnly: boolean;
};

@Component({
  selector: 'app-admin-products',
  standalone: false,
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.css'],
})
export class AdminProductsComponent implements OnInit, OnDestroy {
  items: ProductListItem[] = [];
  total = 0;

  categories: ProductCategoryDto[] = [];
  categoriesLoading = false;
  categoriesError: string | null = null;

  loading = true;
  loadError: string | null = null;
  deletingId: number | null = null;

  search = '';
  categoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;
  inStockOnly = false;

  sortBy: SortBy = 'name';
  sortDir: SortDir = 'asc';

  page = 1;
  pageSize = 10;

  isDeleteDialogOpen = false;
  productToDelete: ProductListItem | null = null;

  categoryOptions = [
    { label: 'All categories', value: null as number | null }
  ];

  pageSizeOptions = [
    { label: '5', value: 5 },
    { label: '10', value: 10 },
    { label: '20', value: 20 },
    { label: '50', value: 50 }
  ];

  private filtersChanged$ = new Subject<FilterSnapshot>();
  private sub = new Subscription();
  private lastAppliedKey = '';

  constructor(
    private productsService: ProductsApiService,
    private router: Router,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.loadCategories();
    this.loadProducts();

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
          this.loadProducts();
        })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get busy(): boolean {
    return this.loading || this.deletingId !== null;
  }

  get totalPages(): number {
    const pages = Math.ceil((this.total ?? 0) / (this.pageSize ?? 10));
    return Math.max(1, pages);
  }

  get deleteDialogData(): ConfirmationDialogData {
    return {
      title: 'Delete product',
      message: this.productToDelete
        ? `Are you sure you want to delete "${this.productToDelete.name}"? This action cannot be undone.`
        : 'Are you sure you want to delete this product? This action cannot be undone.',
      confirmText: 'Delete',
      cancelText: 'Cancel',
      variant: 'danger',
      loading: this.productToDelete !== null && this.deletingId === this.productToDelete.productId,
    };
  }

  retry(): void {
    if (this.loading) return;
    this.loadProducts();
  }

  retryCategories(): void {
    if (this.categoriesLoading) return;
    this.loadCategories();
  }

  goToCreate(): void {
    this.router.navigate(['/admin/products/new']);
  }

  edit(id: number): void {
    if (this.busy) return;
    this.router.navigate(['/admin/products', id, 'edit']);
  }

  manageImages(id: number): void {
    if (this.busy) return;
    this.router.navigate(['/admin/products', id, 'images']);
  }

  openDeleteDialog(product: ProductListItem): void {
    if (this.busy) return;

    this.productToDelete = product;
    this.isDeleteDialogOpen = true;
  }

  closeDeleteDialog(): void {
    if (this.deletingId !== null) return;

    this.isDeleteDialogOpen = false;
    this.productToDelete = null;
  }

  confirmDelete(): void {
    if (!this.productToDelete || this.busy) return;

    const product = this.productToDelete;
    this.deletingId = product.productId;

    this.productsService.deleteProduct(product.productId).subscribe({
      next: () => {
        this.deletingId = null;
        this.isDeleteDialogOpen = false;
        this.productToDelete = null;
        this.loadProducts();

        this.toastService.show(
          'Success',
          'Product deleted successfully.',
          'success'
        );
      },
      error: () => {
        this.deletingId = null;
        alert('Failed to delete product.');
      },
    });
  }

  onFiltersChanged(): void {
    const snap: FilterSnapshot = {
      search: (this.search ?? '').trim(),
      categoryId: this.categoryId ?? null,
      minPrice: this.minPrice ?? null,
      maxPrice: this.maxPrice ?? null,
      inStockOnly: !!this.inStockOnly,
    };
    this.filtersChanged$.next(snap);
  }

  clearFilters(): void {
    if (this.busy) return;

    this.search = '';
    this.categoryId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.inStockOnly = false;

    this.sortBy = 'name';
    this.sortDir = 'asc';

    this.page = 1;
    this.pageSize = 10;

    this.loadProducts();
  }

  toggleSort(col: SortBy): void {
    if (this.busy) return;

    if (this.sortBy === col) {
      this.sortDir = this.sortDir === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortBy = col;
      this.sortDir = 'asc';
    }

    this.page = 1;
    this.loadProducts();
  }

  changePageSize(): void {
    if (this.busy) return;
    this.page = 1;
    this.loadProducts();
  }

  prevPage(): void {
    if (this.busy) return;
    if (this.page <= 1) return;
    this.page--;
    this.loadProducts();
  }

  nextPage(): void {
    if (this.busy) return;
    if (this.page >= this.totalPages) return;
    this.page++;
    this.loadProducts();
  }

  private syncCategoryOptions(): void {
    this.categoryOptions = [
      { label: 'All categories', value: null as number | null },
      ...this.categories.map((c) => ({
        label: c.name,
        value: c.categoryId,
      })),
    ];
  }

  private loadCategories(): void {
    this.categoriesLoading = true;
    this.categoriesError = null;

    this.productsService.getProductCategories(true).subscribe({
      next: (res: ProductCategoryDto[]) => {
        this.categories = res ?? [];
        this.syncCategoryOptions();
        this.categoriesLoading = false;
      },
      error: (err: any) => {
        this.categoriesLoading = false;
        this.categoriesError = err?.error?.message ?? 'Failed to load categories.';
      },
    });
  }

  private loadProducts(): void {
    const key = JSON.stringify({
      search: (this.search ?? '').trim(),
      categoryId: this.categoryId ?? null,
      minPrice: this.minPrice ?? null,
      maxPrice: this.maxPrice ?? null,
      inStockOnly: this.inStockOnly ? true : false,
      sortBy: this.sortBy,
      sortDir: this.sortDir,
      page: this.page,
      pageSize: this.pageSize,
    });

    if (this.loading && key === this.lastAppliedKey) return;
    this.lastAppliedKey = key;

    this.loading = true;
    this.loadError = null;

    const min = this.minPrice ?? null;
    const max = this.maxPrice ?? null;
    if (min !== null && max !== null && min > max) {
      this.loading = false;
      this.loadError = 'Min price cannot be greater than Max price.';
      return;
    }

    this.productsService
      .getProducts({
        search: (this.search ?? '').trim() || undefined,
        categoryId: this.categoryId ?? undefined,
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
          this.items = (res?.items ?? []) as any;
          this.total = res?.total ?? 0;

          if (this.page > this.totalPages) {
            this.page = this.totalPages;
          }

          this.loading = false;
        },
        error: (err: any) => {
          this.loading = false;
          this.loadError = err?.error?.message ?? 'Failed to load products.';
        },
      });
  }
}
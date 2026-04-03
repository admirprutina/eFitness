import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgForm } from '@angular/forms';

import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import {
  UpdateProductRequest,
  ProductDetailsDto,
  ProductCategoryDto,
} from '../../../../../api-services/products/products-api.model';
import { ToastService } from '../../../../../core/services/ui/toast.service';

type EditProductModel = {
  name: string;
  description?: string | null;
  price: number | null;
  quantity: number | null;
  categoryId: number | null;
};

type SelectOption = {
  label: string;
  value: number | null;
};

@Component({
  selector: 'app-admin-product-edit',
  standalone: false,
  templateUrl: './product-edit.component.html',
  styleUrls: ['./product-edit.component.css'],
})
export class AdminProductEditComponent implements OnInit {
  productId!: number;

  model: EditProductModel = {
    name: '',
    description: '',
    price: null,
    quantity: null,
    categoryId: null,
  };

  categories: ProductCategoryDto[] = [];
  categoryOptions: SelectOption[] = [];

  categoriesLoading = false;
  categoriesError: string | null = null;

  loading = true;
  saving = false;
  error: string | null = null;

  submitted = false;
  showForm = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productsService: ProductsApiService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.error = 'Invalid product id.';
      this.loading = false;
      this.showForm = false;
      return;
    }

    this.productId = id;

    this.loadCategories();

    this.productsService.getById(id).subscribe({
      next: (product: ProductDetailsDto) => {
        this.model = {
          name: product.name,
          description: product.description,
          price: product.price,
          quantity: product.quantity,
          categoryId: (product as any).categoryId ?? null,
        };

        this.loading = false;
        this.showForm = true;

        if ((this.model.categoryId == null || this.model.categoryId === 0) && this.categories.length > 0) {
          this.model.categoryId = this.categories[0].categoryId;
        }
      },
      error: () => {
        this.error = 'Failed to load product.';
        this.loading = false;
        this.showForm = false;
      },
    });
  }

  private loadCategories(): void {
    this.categoriesLoading = true;
    this.categoriesError = null;

    this.productsService.getProductCategories(true).subscribe({
      next: (cats: ProductCategoryDto[]) => {
        this.categories = cats ?? [];
        this.categoryOptions = this.categories.map(c => ({
          label: c.name,
          value: c.categoryId,
        }));

        this.categoriesLoading = false;

        if ((this.model.categoryId == null || this.model.categoryId === 0) && this.categories.length > 0) {
          this.model.categoryId = this.categories[0].categoryId;
        }
      },
      error: () => {
        this.categoriesLoading = false;
        this.categoriesError = 'Failed to load categories.';
        this.categoryOptions = [];
      },
    });
  }

  retryCategories(): void {
    if (this.categoriesLoading || this.saving) return;
    this.loadCategories();
  }

  cancel(): void {
    if (this.saving) return;
    this.router.navigate(['/admin/products']);
  }

  save(form: NgForm): void {
    if (this.saving || this.loading) return;

    this.submitted = true;
    this.error = null;
    this.model.name = (this.model.name ?? '').trim();

    if (!this.model.name) {
      this.error = 'Name is required.';
      return;
    }

    if (!this.model.categoryId) {
      this.error = 'Category is required.';
      return;
    }

    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    const body: UpdateProductRequest = {
      name: this.model.name,
      description: (this.model.description ?? '').trim() || null,
      price: this.model.price ?? 0,
      quantity: this.model.quantity ?? 0,
      categoryId: this.model.categoryId,
    };

    this.saving = true;

    this.productsService.updateProduct(this.productId, body).subscribe({
      next: () => {
        this.toastService.show(
          'Success',
          'Product changed successfully.',
          'success'
        );
        this.router.navigate(['/admin/products']);
      },
      error: () => {
        this.saving = false;
        this.error = 'Failed to update product.';
      },
    });
  }
}
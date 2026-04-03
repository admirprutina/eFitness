import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { NgForm } from '@angular/forms';

import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import {
  CreateProductRequest,
  ProductCategoryDto,
} from '../../../../../api-services/products/products-api.model';
import { ToastService } from '../../../../../core/services/ui/toast.service';

type CreateProductModel = {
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
  selector: 'app-admin-product-create',
  standalone: false,
  templateUrl: './product-create.component.html',
  styleUrls: ['./product-create.component.css'],
})
export class AdminProductCreateComponent implements OnInit {
  model: CreateProductModel = {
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

  saving = false;
  uploading = false;

  error: string | null = null;
  uploadError: string | null = null;

  selectedFiles: File[] = [];
  createdProductId: number | null = null;

  submitted = false;

  constructor(
    private router: Router,
    private productsService: ProductsApiService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.loadCategories();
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
    if (this.categoriesLoading || this.busy) return;
    this.loadCategories();
  }

  get busy(): boolean {
    return this.saving || this.uploading;
  }

  cancel(): void {
    if (this.busy) return;
    this.router.navigate(['/admin/products']);
  }

  onFilesSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files) return;

    this.selectedFiles = Array.from(input.files);
    this.uploadError = null;
  }

  clearSelection(fileInput: HTMLInputElement): void {
    this.selectedFiles = [];
    fileInput.value = '';
    this.uploadError = null;
  }

  save(form: NgForm, fileInput: HTMLInputElement): void {
    if (this.busy) return;

    this.submitted = true;
    this.error = null;
    this.uploadError = null;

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

    const body: CreateProductRequest = {
      name: this.model.name,
      description: (this.model.description ?? '').trim() || null,
      price: this.model.price ?? 0,
      quantity: this.model.quantity ?? 0,
      categoryId: this.model.categoryId,
    };

    this.saving = true;

    this.productsService.createProduct(body).subscribe({
      next: (res: { id: number }) => {
        const newId = res?.id ?? null;
        this.createdProductId = newId;

        if (!newId || this.selectedFiles.length === 0) {
          this.toastService.show(
            'Success',
            'Product added successfully.',
            'success'
          );
          this.router.navigate(['/admin/products']);
          return;
        }

        this.uploading = true;

        this.productsService.uploadProductImages(newId, this.selectedFiles).subscribe({
          next: () => {
            this.uploading = false;
            this.toastService.show(
              'Success',
              'Product added successfully.',
              'success'
            );
            this.router.navigate(['/admin/products']);
          },
          error: (err: any) => {
            this.uploading = false;
            this.saving = false;
            this.uploadError =
              err?.error?.message ?? err?.error ?? 'Images upload failed. You can retry.';
          },
        });
      },
      error: (err: any) => {
        this.saving = false;
        this.error = err?.error?.message ?? 'Failed to create product.';
      },
      complete: () => {
        if (this.selectedFiles.length === 0) {
          this.saving = false;
        }
      },
    });
  }
}
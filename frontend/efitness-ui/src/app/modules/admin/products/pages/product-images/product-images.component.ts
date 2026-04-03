import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import { ProductImageItem } from '../../../../../api-services/products/products-api.model';
import { environment } from '../../../../../../environments/environment';

@Component({
  selector: 'app-admin-product-images',
  standalone: false,
  templateUrl: './product-images.component.html',
  styleUrls: ['./product-images.component.css'],
})
export class AdminProductImagesComponent implements OnInit {
  productId!: number;

  selectedFiles: File[] = [];
  uploading = false;
  uploadError: string | null = null;
  uploadedUrls: string[] = [];

  images: ProductImageItem[] = [];
  loading = true;
  workingId: number | null = null;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productsService: ProductsApiService
  ) {}

  ngOnInit(): void {
    this.productId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadImages();
  }

  back(): void {
    this.router.navigate(['/admin/products']);
  }

  onFilesSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files) return;

    this.selectedFiles = Array.from(input.files);
    this.uploadError = null;
  }

  upload(fileInput: HTMLInputElement): void {
    if (this.uploading || this.selectedFiles.length === 0) return;

    this.uploading = true;
    this.uploadError = null;

    this.productsService.uploadProductImages(this.productId, this.selectedFiles).subscribe({
      next: (urls: string[]) => {
        this.uploadedUrls = urls ?? [];
        this.uploading = false;

        this.clearSelection(fileInput);
        this.loadImages();
      },
      error: (err: any) => {
        this.uploading = false;
        this.uploadError = err?.error ?? 'Failed to upload images.';
      },
    });
  }

  clearSelection(fileInput: HTMLInputElement): void {
    this.selectedFiles = [];
    fileInput.value = '';
  }

  loadImages(): void {
    this.loading = true;
    this.error = null;

    this.productsService.getProductImages(this.productId).subscribe({
      next: (res: ProductImageItem[]) => {
        this.images = res ?? [];
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.error = 'Failed to load images.';
      },
    });
  }

  deleteImage(img: ProductImageItem): void {
    if (this.workingId) return;

    const ok = confirm(`Delete image "${img.fileName}"?`);
    if (!ok) return;

    this.workingId = img.productImageId;

    this.productsService.deleteProductImage(this.productId, img.productImageId).subscribe({
      next: () => {
        this.workingId = null;
        this.loadImages();
      },
      error: () => {
        this.workingId = null;
        alert('Failed to delete image.');
      },
    });
  }

  replaceImage(img: ProductImageItem, event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const resetInput = () => setTimeout(() => (input.value = ''), 0);

    if (this.workingId !== null) {
      resetInput();
      return;
    }

    this.workingId = img.productImageId;

    this.productsService.updateProductImage(this.productId, img.productImageId, file).subscribe({
      next: () => {
        this.workingId = null;
        resetInput();
        this.loadImages();
      },
      error: (err: any) => {
        this.workingId = null;
        resetInput();
        console.error('Update failed:', err);
        alert('Failed to update image.');
      },
    });
  }

  fullUrl(path: string): string {
    if (!path) return '';
    if (path.startsWith('http')) return path;

    const apiRoot = new URL(environment.apiUrl).origin;
    return `${apiRoot}${path.startsWith('/') ? '' : '/'}${path}`;
  }

  onImgError(e: Event): void {
    const img = e.target as HTMLImageElement;
    img.style.display = 'none';
  }

  setPrimary(img: ProductImageItem): void {
    if (this.workingId !== null) return;
    if (img.isPrimary) return;

    this.workingId = img.productImageId;

    this.productsService.setPrimaryProductImage(this.productId, img.productImageId).subscribe({
      next: () => {
        this.workingId = null;
        this.images = this.images.map((x) => ({
          ...x,
          isPrimary: x.productImageId === img.productImageId,
        }));
      },
      error: () => {
        this.workingId = null;
        alert('Failed to set primary image.');
      },
    });
  }
}

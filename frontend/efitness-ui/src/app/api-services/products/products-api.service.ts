import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import {
  ProductListItem,
  PageResult,
  GetProductsParams,
  ProductDetailsDto,
  CreateProductRequest,
  UpdateProductRequest,
  ProductCategoryDto,
  UploadImagesResponse,
  ProductImageItem,
} from './products-api.model';

@Injectable()
export class ProductsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Products`;

  constructor(private http: HttpClient) {}

  getProducts(paramsObj: GetProductsParams = {}): Observable<PageResult<ProductListItem[]>> {
    let params = new HttpParams();

    const search = paramsObj.search?.trim();
    if (search) params = params.set('search', search);

    if (paramsObj.categoryId != null) params = params.set('categoryId', paramsObj.categoryId);

    if (paramsObj.minPrice != null) params = params.set('minPrice', paramsObj.minPrice);
    if (paramsObj.maxPrice != null) params = params.set('maxPrice', paramsObj.maxPrice);

    if (paramsObj.inStockOnly) params = params.set('inStockOnly', 'true');

    if (paramsObj.sortBy) params = params.set('sortBy', paramsObj.sortBy);
    if (paramsObj.sortDir) params = params.set('sortDir', paramsObj.sortDir);

    const page = paramsObj.page ?? 1;
    const pageSize = paramsObj.pageSize ?? 10;

    params = params.set('Paging.Page', page);
    params = params.set('Paging.PageSize', pageSize);

    return this.http.get<PageResult<ProductListItem[]>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<ProductDetailsDto> {
    return this.http.get<ProductDetailsDto>(`${this.baseUrl}/${id}`);
  }

  createProduct(body: CreateProductRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, body);
  }

  updateProduct(id: number, body: UpdateProductRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, body);
  }

  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getProductCategories(onlyActive: boolean = true): Observable<ProductCategoryDto[]> {
    return this.http.get<ProductCategoryDto[]>(
      `${environment.apiUrl}/ProductCategories`,
      { params: { onlyActive } }
    );
  }

  uploadProductImages(productId: number, files: File[]): Observable<UploadImagesResponse> {
    const form = new FormData();
    files.forEach(f => form.append('Files', f, f.name));
    return this.http.post<UploadImagesResponse>(`${this.baseUrl}/${productId}/images`, form);
  }

  getProductImages(productId: number): Observable<ProductImageItem[]> {
    return this.http.get<ProductImageItem[]>(`${this.baseUrl}/${productId}/images`);
  }

  deleteProductImage(productId: number, imageId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${productId}/images/${imageId}`);
  }

  updateProductImage(productId: number, imageId: number, file: File): Observable<string> {
    const form = new FormData();
    form.append('File', file, file.name);

    return this.http.put(`${this.baseUrl}/${productId}/images/${imageId}`, form, {
      responseType: 'text'
    });
  }

  setPrimaryProductImage(productId: number, imageId: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${productId}/images/${imageId}/primary`, {});
  }
}

export interface ProductListItem {
  productId: number;
  name: string;
  price: number;
  quantity: number;

  categoryId?: number;
  categoryName?: string | null;

  primaryImageRelativePath?: string | null;
}


export interface PageResult<T> {
  total: number;
  items: T;
}

export type GetProductsParams = {
  search?: string;
  categoryId?: number | null;
  minPrice?: number | null;
  maxPrice?: number | null;
  inStockOnly?: boolean;

  sortBy?: 'name' | 'price' | 'quantity' | 'category';
  sortDir?: 'asc' | 'desc';

  page?: number;
  pageSize?: number;
};

export type CreateProductRequest = {
  name: string;
  description?: string | null;
  price: number;
  quantity: number;
  categoryId: number;
};

export type UpdateProductRequest = {
  name: string;
  description?: string | null;
  price: number;
  quantity: number;
  categoryId: number;
};

export type ProductDetailsDto = {
  id: number;
  name: string;
  description?: string | null;
  price: number;
  quantity: number;
  categoryId: number;
  categoryName?: string;
  images: ProductImageItem[];
};

export type UploadImagesResponse = string[];

export type ProductImageItem = {
  productImageId: number;
  relativePath: string;
  fileName: string;
  isPrimary: boolean;
  createdAtUtc: string;
};

export type ProductCategoryDto = {
  categoryId: number;
  name: string;
};

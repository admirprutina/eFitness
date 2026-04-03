export interface CartItemDto {
  cartItemId: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
  availableStock: number;
  imageUrl: string | null;
}

export interface CartDto {
  memberId: number;
  items: CartItemDto[];
  totalPrice: number;
}

export interface AddToCartRequest {
  productId: number;
  quantity: number;
}

export interface CheckoutRequest {
  memberId: number;
  paymentMethod: string;
  notes: string | null;
}

export interface CheckoutResultDto {
  orderId: number;
  totalPrice: number;
  itemCount: number;
}

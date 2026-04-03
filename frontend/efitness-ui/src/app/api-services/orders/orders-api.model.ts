export interface OrderListItem {
  orderId: number;
  memberId: number;
  orderedAt: string;
  status: string;
  totalPrice: number;
}

export interface OrderItemDto {
  orderItemId: number;
  productId: number;
  productName: string;
  quantity: number;
  price: number;
}

export interface OrderDetailDto {
  orderId: number;
  memberId: number;
  orderedAt: string;
  status: string;
  totalPrice: number;
  items: OrderItemDto[];
}

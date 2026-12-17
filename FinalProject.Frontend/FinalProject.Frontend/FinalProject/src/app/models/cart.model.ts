
export interface Cart {
  cartId: number;
  customerId: number;
  updatedAt: string | null;
}

export interface CartItem {
  cartItemId: number;
  cartId: number;
  productId: number;
  quantity: number;
  addedAt: string | null;
  productName: string;
  description: string | null;
  price: number;
  imageUrl: string | null;
  totalPrice: number;
}

export interface AddToCartRequest {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemRequest {
  quantity: number;
}

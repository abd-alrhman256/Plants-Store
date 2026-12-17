
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import {
  CartItem,
  AddToCartRequest,
  UpdateCartItemRequest
} from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private apiUrl = 'https://localhost:7128/api/Cart';

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  // Get all cart items
  getCartItems(): Observable<CartItem[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/items`,
      { headers: this.getHeaders() }
    ).pipe(
      map(items => items.map(item => ({
        cartItemId: Number(item.productId),
        cartId: 0,
        productId: Number(item.productId),
        quantity: Number(item.quantity),
        addedAt: null,
        productName: item.name,
        description: null,
        price: Number(item.price),
        imageUrl: item.imageUrl,
        totalPrice: Number(item.lineTotal)
      })))
    );
  }

  // Add product to cart
  addToCart(request: AddToCartRequest): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/add`,
      request,
      { headers: this.getHeaders() }
    );
  }

  // Update item quantity using Product ID
  updateCartItem(
    productId: number,
    request: UpdateCartItemRequest
  ): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/update/${productId}`,
      request,
      { headers: this.getHeaders() }
    );
  }

  // Remove item using Product ID
  removeCartItem(productId: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/remove/${productId}`,
      { headers: this.getHeaders() }
    );
  }

  // Clear cart
  clearCart(): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/clear`,
      { headers: this.getHeaders() }
    );
  }

  // Get cart total
  getCartTotal(): Observable<any> {
    return this.http.get(
      `${this.apiUrl}/total`,
      { headers: this.getHeaders() }
    );
  }

  // Get cart count
  getCartCount(): Observable<any> {
    return this.http.get(
      `${this.apiUrl}/count`,
      { headers: this.getHeaders() }
    );
  }
}

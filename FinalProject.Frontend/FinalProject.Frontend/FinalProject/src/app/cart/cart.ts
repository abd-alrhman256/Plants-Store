
import { Component, OnInit, ChangeDetectorRef  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CartService } from '../api-services/cart';
import { CartItem } from '../models/cart.model';
import { Router, RouterLink } from '@angular/router';
@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class CartComponent implements OnInit {

  cartItems: CartItem[] = [];
  loading = false;
  errorMessage = '';

  constructor(
  private cartService: CartService,
  private cdr: ChangeDetectorRef,
  private router: Router
) {}

  ngOnInit(): void {
    this.loadCartItems();
  }

  loadCartItems(): void {
  this.loading = true;
  this.errorMessage = '';

  this.cartService.getCartItems().subscribe({
    next: (items) => {
      console.log('Cart items received:', items);

      this.cartItems = items;
      this.loading = false;

      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Error loading cart:', error);

      this.errorMessage = 'Could not load your cart.';
      this.loading = false;

      this.cdr.detectChanges();
    }
  });
}

  updateQuantity(item: CartItem, quantity: number): void {
  if (quantity < 1) return;

  this.cartService.updateCartItem(
    item.productId,
    { quantity }
  ).subscribe({
    next: () => this.loadCartItems(),
    error: (error) => console.error('Error updating quantity:', error)
  });
}

removeItem(productId: number): void {
  this.cartService.removeCartItem(productId).subscribe({
    next: () => this.loadCartItems(),
    error: (error) => console.error('Error removing item:', error)
  });
}

  goToCheckout(): void {
  console.log('Checkout button clicked!');
  this.router.navigate(['/checkout']);
}
testClick(): void {
  alert('Button is working!');
}
  get totalPrice(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.totalPrice,
      0
    );
  }
}

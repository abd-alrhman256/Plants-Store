
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { CartService } from '../api-services/cart';
import { Order as OrderService } from '../api-services/order';
import { CartItem } from '../models/cart.model';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class CheckoutComponent implements OnInit {

  cartItems: CartItem[] = [];

  customerName = '';
  phone = '';
  deliveryAddress = '';

  loading = false;
  isPlacingOrder = false;

  errorMessage = '';
  orderConfirmed = false;
  orderId: number | null = null;

  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCartItems();
  }

  loadCartItems(): void {
    this.loading = true;
    this.errorMessage = '';

    this.cartService.getCartItems().subscribe({
      next: (items) => {
        this.cartItems = items || [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading checkout items:', error);
        this.errorMessage = 'Could not load your order details.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  get totalPrice(): number {
    return this.cartItems.reduce(
      (total, item) => total + Number(item.totalPrice),
      0
    );
  }

  get totalItems(): number {
    return this.cartItems.reduce(
      (total, item) => total + Number(item.quantity),
      0
    );
  }

  confirmOrder(): void {

    if (this.cartItems.length === 0 || this.isPlacingOrder) {
      return;
    }

    // Validate customer information
    if (
      !this.customerName.trim() ||
      !this.phone.trim() ||
      !this.deliveryAddress.trim()
    ) {
      this.errorMessage = 'Please enter your name, phone number and delivery address.';
      return;
    }

    this.isPlacingOrder = true;
    this.errorMessage = '';

    const orderData = {
      customerName: this.customerName.trim(),
      phone: this.phone.trim(),
      deliveryAddress: this.deliveryAddress.trim(),
      paymentMethod: 'Cash on Delivery'
    };

    this.orderService.placeOrder(orderData).subscribe({

      next: (response) => {

        console.log('Order placed successfully:', response);

        this.orderId = response.orderId ?? response.OrderId;
        this.orderConfirmed = true;

        this.isPlacingOrder = false;
        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Error placing order:', error);

        const apiError = error.error;

        this.errorMessage =
          typeof apiError === 'string'
            ? apiError
            : apiError?.message ||
              apiError?.Message ||
              'Could not place your order. Please try again.';

        this.isPlacingOrder = false;
        this.cdr.detectChanges();
      }

    });
  }
}

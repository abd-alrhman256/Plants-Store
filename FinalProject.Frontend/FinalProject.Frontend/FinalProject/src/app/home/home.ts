
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Product } from '../api-services/product';
import { RouterLink } from '@angular/router';
import { CartService } from '../api-services/cart';
@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {

  products: any[] = [];
  isLoading = false;
  errorMessage = '';

  addingProductId: number | null = null;
  cartMessage = '';
  cartErrorMessage = '';

  constructor(
    private productService: Product,
  private cartService: CartService,
  private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.getPlants();
  }

  getPlants(): void {
    this.isLoading = true;

    this.productService.getProducts().subscribe({

      next: (response: any[]) => {

        console.log('API RESPONSE:', response);

        this.products = response.filter(
          product => product.isPlant === true &&
                     product.isActive === true
        );

        this.isLoading = false;
        this.cdr.markForCheck();
      },

      error: (error) => {

        console.error('Error loading plants:', error);

        this.errorMessage = 'Could not load plants. Please try again.';
        this.isLoading = false;

        this.cdr.markForCheck();
      }
    });
  }

  addToCart(product: any): void {

    this.addingProductId = product.productId;
    this.cartMessage = '';
    this.cartErrorMessage = '';

    this.cartService.addToCart({
      productId: product.productId,
      quantity: 1
    }).subscribe({

      next: (response) => {

        console.log('Product added:', response);

        this.cartMessage = product.name + ' added to your cart successfully!';

        this.addingProductId = null;
        this.cdr.markForCheck();
      },

      error: (error) => {

        console.error('Error adding product to cart:', error);

        this.cartErrorMessage =
          'Could not add product to cart. Please login and try again.';

        this.addingProductId = null;
        this.cdr.markForCheck();
      }
    });
  }
}

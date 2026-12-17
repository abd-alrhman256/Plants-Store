import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Order as OrderService } from '../../../api-services/order';
interface OrderItemData {
  orderItemId: number;
  orderId: number;
  productId: number;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

interface OrderData {
  orderId: number;
  orderNumber: string;
  customerName: string;
  phone: string;
  deliveryAddress: string;
  paymentMethod: string;
  totalAmount: number;
  status: string;
  createdAt: string;
  orderItems: OrderItemData[];
}

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-orders.html',
  styleUrl: './admin-orders.css'
})
export class AdminOrders implements OnInit {

  orders: OrderData[] = [];

  isLoading = false;
  updatingOrderId: number | null = null;

  errorMessage = '';
  successMessage = '';

  statuses = [
    'Pending',
    'Confirmed',
    'Shipped',
    'Delivered',
    'Cancelled'
  ];

  constructor(private orderService: OrderService) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.orderService.getallorder().subscribe({
      next: (response: OrderData[]) => {
        this.orders = response || [];
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading orders:', error);
        this.errorMessage = 'Failed to load orders. Please try again.';
        this.isLoading = false;
      }
    });
  }

  updateOrderStatus(order: OrderData, newStatus: string): void {

    if (newStatus === order.status) {
      return;
    }

    this.updatingOrderId = order.orderId;
    this.errorMessage = '';
    this.successMessage = '';

    this.orderService
      .updatorderstate(order.orderId, newStatus)
      .subscribe({
        next: () => {
          order.status = newStatus;

          this.successMessage =
            `Order ${order.orderNumber} updated to ${newStatus} successfully.`;

          this.updatingOrderId = null;
        },
        error: (error) => {
          console.error('Error updating order status:', error);

          this.errorMessage =
            error.error || 'Failed to update order status.';

          this.updatingOrderId = null;
        }
      });
  }

}
import { OrderItem } from '../api-services/order-item';
import { Order } from '../api-services/order';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-orders',
  styleUrl: './orders.css',
  templateUrl: './orders.html',
})
export class Orders implements OnInit {

  orders: any[] = [];
  orderItem: any[] = [];

  orderNumber = '';

  errorMessage = '';
  detailsError = '';

  selectedOrderId: number | null = null;
  selectedOrderNumber = '';

  constructor(
    private order: Order,
    private oderitems: OrderItem,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  private getArray(res: any, keys: string[] = []): any[] {

    if (Array.isArray(res)) {
      return res;
    }

    for (const key of keys) {
      if (Array.isArray(res?.[key])) {
        return res[key];
      }
    }

    if (Array.isArray(res?.$values)) {
      return res.$values;
    }

    return res && typeof res === 'object' ? [res] : [];
  }

  loadOrders(): void {

    this.errorMessage = '';

    this.order.getallorder().subscribe({

      next: (data: any) => {

        console.log('All Orders:', data);

        this.orders = this.getArray(data, [
          'data',
          'orders',
          'result'
        ]);

        this.cdr.detectChanges();
      },

      error: (err: any) => {

        console.error('Loading orders error:', err);

        this.errorMessage = 'Could not load orders.';
        this.orders = [];

        this.cdr.detectChanges();
      }
    });
  }

  searchOrder(): void {

    const number = this.orderNumber.trim();

    if (!number) {
      this.loadOrders();
      return;
    }

    this.errorMessage = '';
    this.closeDetails();

    this.order.getorderbynumberorder(number).subscribe({

      next: (res: any) => {

        console.log('Search Result:', res);

        this.orders = this.getArray(res, [
          'data',
          'order',
          'result',
          'orders'
        ]);

        if (this.orders.length === 0) {
          this.errorMessage = 'Order not found.';
        }

        this.cdr.detectChanges();
      },

      error: (err: any) => {

        console.error('Search error:', err);

        this.orders = [];
        this.errorMessage = 'Order not found.';

        this.cdr.detectChanges();
      }
    });
  }

  resetOrders(): void {

    this.orderNumber = '';
    this.closeDetails();
    this.loadOrders();
  }

  updateOrderStatus(id: number, status: string): void {

    this.order.updatorderstate(id, status).subscribe({

      next: () => {

        const selectedOrder = this.orders.find(
          o => o.orderId === id
        );

        if (selectedOrder) {
          selectedOrder.status = status;
        }

        this.cdr.detectChanges();

        alert('Order status updated successfully');
      },

      error: (err: any) => {

        console.error('Update status error:', err);

        this.cdr.detectChanges();

        alert('Failed to update order status');
      }
    });
  }

  getOrderDetails(id: number): void {

    this.selectedOrderId = id;
    this.orderItem = [];
    this.detailsError = '';

    const selectedOrder = this.orders.find(
      o => o.orderId === id
    );

    this.selectedOrderNumber =
      selectedOrder?.orderNumber || '';

    this.oderitems.GetOrderItemsByOrderID(id).subscribe({

      next: (res: any) => {

        console.log('Order Details:', res);

        this.orderItem = this.getArray(res, [
          'data',
          'orderItems',
          'items',
          'result'
        ]);

        this.cdr.detectChanges();
      },

      error: (err: any) => {

        console.error('Details error:', err);

        this.orderItem = [];
        this.detailsError = 'Failed to load order details.';

        this.cdr.detectChanges();
      }
    });
  }

  closeDetails(): void {

    this.orderItem = [];
    this.selectedOrderId = null;
    this.selectedOrderNumber = '';
    this.detailsError = '';
  }
}
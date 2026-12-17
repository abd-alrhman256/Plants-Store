
import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink , RouterLinkActive } from '@angular/router';
import { Chart, registerables } from 'chart.js';
import { Dashboard } from '../../api-services/dashboard';

Chart.register(...registerables);

@Component({
  imports: [CommonModule, RouterLink, RouterLinkActive],
  standalone: true,
  selector: 'app-admin-dashboard',
  styleUrl: './admin-dashboard.css',
  templateUrl: './admin-dashboard.html',
})
export class AdminDashboard implements OnInit, OnDestroy {

  @ViewChild('ordersChart')
  ordersChart?: ElementRef<HTMLCanvasElement>;

  chart: Chart | undefined;

  stats: any = null;
  isLoading = true;
  errorMessage = '';

  constructor(
    private dashbord: Dashboard,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  loadDashboard(): void {

    this.errorMessage = '';

    this.dashbord.getDashboardStats().subscribe({

      next: (data: any) => {

        console.log('Dashboard stats:', data);

        // API returns an array containing one object
        const result = Array.isArray(data) ? data[0] : data;

        // Map API properties to Angular properties
        this.stats = {
       
  totalOrders: result.totalOrders,
  totalSales: result.totalSales,
  pendingOrders: result.pendingOrders,
  confirmedOrders: result.confirmedOrders,
  shippedOrders: result.shippedOrders,
  deliveredOrders: result.deliveredOrders,
  cancelledOrders: result.cancelledOrders

};
        
   console.log('RESULT:', result);
console.log('TOTAL:', result?.totaL_ORDERS);
console.log('STATS:', this.stats);
        this.isLoading = false;

        this.cdr.detectChanges();

        this.createChart();
      },

      error: (error: any) => {

        console.error('Dashboard error:', error);

        this.errorMessage =
          'Could not load dashboard statistics.';

        this.isLoading = false;

        this.cdr.detectChanges();
      }
    });
 
    this.isLoading = true;
  }

  createChart(): void {

    if (!this.ordersChart || !this.stats) return;

    this.chart?.destroy();

    this.chart = new Chart(this.ordersChart.nativeElement, {

      type: 'bar',

      data: {

        labels: [
          'Pending',
          'Confirmed',
          'Shipped',
          'Delivered',
          'Cancelled'
        ],

        datasets: [{

          label: 'Number of Orders',

          data: [
            this.stats.pendingOrders,
            this.stats.confirmedOrders,
            this.stats.shippedOrders,
            this.stats.deliveredOrders,
            this.stats.cancelledOrders
          ],

          backgroundColor: [
            '#f4b942',
            '#6c63ff',
            '#3498db',
            '#2ecc71',
            '#e74c3c'
          ],

          borderRadius: 8
        }]
      },

      options: {

        responsive: true,
        maintainAspectRatio: false,

        plugins: {
          legend: {
            display: false
          }
        },

        scales: {
          y: {
            beginAtZero: true,
            ticks: {
              precision: 0
            }
          }
        }
      }
    });
  }
}

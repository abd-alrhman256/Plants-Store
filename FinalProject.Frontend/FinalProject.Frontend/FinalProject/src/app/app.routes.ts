
import { Routes } from '@angular/router';

import { Login } from './auth/login/login';
import { Admin } from './admins/admin/admin';
import { Home } from './home/home';
import { adminGuard } from './auth/guards/admin-guard';
import { PlantDetails } from './plant-details/plant-details';
import { AdminDashboard } from './admins/admin-dashboard/admin-dashboard';
import { AdminProfile } from './admins/adminprofile/adminprofile';
import { Orders } from './orders/orders';
import { AdminLayout } from './admins/admin-layout/admin-layout';
import { CartComponent } from './cart/cart';
import { CheckoutComponent } from './checkout/checkout';


export const routes: Routes = [

  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: Login },

  { path: 'home', component: Home },

  { path: 'plant-details/:id', component: PlantDetails },

  { path: 'cart', component: CartComponent },

  { path: 'checkout', component: CheckoutComponent },

  {
    path: '',
    component: AdminLayout,
    canActivate: [adminGuard],
    children: [
      { path: 'dashboard', component: AdminDashboard },
      { path: 'admin', component: Admin },
      { path: 'admin-orders', component: Orders },
      { path: 'admin-profile', component: AdminProfile }
    ]
  },

  { path: '**', redirectTo: 'home' }
];

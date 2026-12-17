
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';

export const adminGuard: CanActivateFn = () => {

  const router = inject(Router);

  const token = localStorage.getItem('token');

  // No token means the user is not logged in
  if (!token) {
    router.navigate(['/login']);
    return false;
  }

  try {

    const data: any = jwtDecode(token);

    // Check token expiration
    if (!data.exp || data.exp * 1000 <= Date.now()) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');

      router.navigate(['/login']);
      return false;
    }

    const role =
      data['role'] ||
      data['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

    // Only Admin can access this page
    if (role === 'Admin') {
      return true;
    }

    // Customer cannot access Admin
    router.navigate(['/home']);
    return false;

  } catch (error) {

    localStorage.removeItem('token');
    localStorage.removeItem('user');

    router.navigate(['/login']);
    return false;
  }
};

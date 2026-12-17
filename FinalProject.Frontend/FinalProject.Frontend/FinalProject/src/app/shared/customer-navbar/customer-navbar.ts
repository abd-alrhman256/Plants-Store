import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-customer-navbar',
  imports: [CommonModule,RouterLink],
  templateUrl: './customer-navbar.html',
  styleUrl: './customer-navbar.css',
})
export class CustomerNavbar {
    isLoggedIn = false;
  constructor(private routs:Router){}
    goToLogin() {
  this.routs.navigate(['/login']);
}

  
}

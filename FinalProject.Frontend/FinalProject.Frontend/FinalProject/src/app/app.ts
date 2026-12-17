import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CustomerNavbar } from './shared/customer-navbar/customer-navbar';
import { Footer } from './shared/footer/footer';

@Component({
  imports: [RouterOutlet, CustomerNavbar, Footer],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('FinalProject');
}

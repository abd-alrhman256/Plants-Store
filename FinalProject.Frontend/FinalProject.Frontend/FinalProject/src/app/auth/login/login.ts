
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Auth } from '../../api-services/auth';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
  standalone: true
})
export class Login {

  username = new FormControl('', Validators.required);

  password = new FormControl('', [
    Validators.required,
    Validators.minLength(8)
  ]);

  isLoading = false;

  constructor(private auth: Auth) {}

  Login(): void {
    console.log('LOGIN FUNCTION CALLED!');
    console.log('Login button clicked!');
    if (this.username.invalid || this.password.invalid) {
      this.username.markAsTouched();
      this.password.markAsTouched();
      return;
    }
      console.log('Validation passed - sending request');

    this.isLoading = true;

    this.auth.submit(
      this.username.value!,
      this.password.value!
    ).subscribe({

      next: (token: string) => {
        this.isLoading = false;
        console.log('Login successful:', token);

        this.auth.handleLogin(token);
      },

      error: (err) => {
        this.isLoading = false;
        console.log('Login error:', err);

        alert('Invalid username or password');
      }
    });
  }
}


import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private apiUrl = 'https://localhost:7128/api/Login';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  submit(username: string, password: string): Observable<string> {

    const body = {
      username: username,
      password: password
    };

    return this.http.post(this.apiUrl, body, {
      responseType: 'text'
    });
  }

  
handleLogin(token: string): void {

  const data: any = jwtDecode(token);

  console.log('Decoded token:', data);

  const role =
    data['role'] ||
    data['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

  console.log('User role:', role);

  if (role === 'Admin' || role === 'Customer') {

    localStorage.setItem('token', token);
    localStorage.setItem('user', JSON.stringify(data));

    if (role === 'Admin') {
      this.router.navigate(['/dashboard']);
    }
    else {
      this.router.navigate(['/home']);
    }

  }
  else {
    alert('Unauthorized role');
  }
}
}

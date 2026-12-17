import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Dashboard {

  private apiUrl = 'https://localhost:7128/api/Order/GetDashboard';

  constructor(private http: HttpClient) {}

  getDashboardStats(): Observable<any> {

    const token = localStorage.getItem('token');

    return this.http.get<any>(this.apiUrl, {
      headers: {
        Authorization: `Bearer ${token}`
      }
    });
  }
}
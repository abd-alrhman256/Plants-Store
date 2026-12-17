
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OrderItem {

  constructor(private http: HttpClient) {}

  private url = 'https://localhost:7128/api/OrderItem/Getbyorderid';

  GetOrderItemsByOrderID(id: number): Observable<any> {

    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<any>(
      `${this.url}/${id}`,
      { headers }
    );
  }
}

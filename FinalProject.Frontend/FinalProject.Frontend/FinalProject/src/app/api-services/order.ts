
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Order {

  private url = 'https://localhost:7128/api/Order';
  private urlupdatsates = 'https://localhost:7128/api/Order/UpdatStatus';
  private urlgetbunumberorder = 'https://localhost:7128/api/Order/Getbynumberorder';
  private urlgetbyid = 'https://localhost:7128/api/Order/Getbyid';

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  getallorder(): Observable<any> {
    return this.http.get<any>(this.url, {
      headers: this.getHeaders()
    });
  }

  getbyorderid(id: number): Observable<any> {
    return this.http.get<any>(
      `${this.urlgetbyid}/${id}`,
      { headers: this.getHeaders() }
    );
  }

  updatorderstate(id: number, status: string): Observable<any> {
    return this.http.put<any>(
      `${this.urlupdatsates}/${id}/${encodeURIComponent(status)}`,
      {},
      { headers: this.getHeaders() }
    );
  }

  getorderbynumberorder(numorde: string): Observable<any> {
    return this.http.get<any>(
      `${this.urlgetbunumberorder}/${encodeURIComponent(numorde)}`,
      { headers: this.getHeaders() }
    );
  }

  placeOrder(order: any): Observable<any> {
  return this.http.post<any>(
    `${this.url}/PlaceOrder`,
    order,
    { headers: this.getHeaders() }
  );
}
}

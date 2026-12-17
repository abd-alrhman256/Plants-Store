
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Product {

  private apiUrl = 'https://localhost:7128/api/Product_';

  constructor(private http: HttpClient) {}

  // GET ALL PRODUCTS
  getProducts(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }

  // GET PRODUCT BY ID
  getProductById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  // GET FEATURED PRODUCTS
  getFeaturedProducts(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/featured`);
  }

  // GET BEST SELLERS
  getBestSellers(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/bestsellers`);
  }

  // GET JWT TOKEN
  private getHeaders(): HttpHeaders {

    const token = localStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  // CREATE PRODUCT
createProduct(product: any): Observable<string> {
  return this.http.post(
    this.apiUrl,
    product,
    {
      headers: this.getHeaders(),
      responseType: 'text'
    }
  );
}

  // UPDATE PRODUCT
  updateProduct(product: any): Observable<string> {
  return this.http.put(
    this.apiUrl,
    product,
    {
      headers: this.getHeaders(),
      responseType: 'text'
    }
  );
}

  // DELETE PRODUCT
  deleteProduct(id: number): Observable<string> {
  return this.http.delete(
    `${this.apiUrl}/${id}`,
    {
      headers: this.getHeaders(),
      responseType: 'text'
    }
  );
  }
  // UPLOAD PRODUCT IMAGE
uploadImage(file: File): Observable<any> {
  const formData = new FormData();
  formData.append('file', file);

  return this.http.post(
    `${this.apiUrl}/upload-image`,
    formData,
    { headers: this.getHeaders() }
  );
}
} 


import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PlantDetails {

  private apiUrl = 'https://localhost:7128/api/Plant_Details_';

  constructor(private http: HttpClient) {}

  getPlantDetailsByProductId(id: number): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/byProductId/${id}`
    );
  }
}

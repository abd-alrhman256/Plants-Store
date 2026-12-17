
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PlantType {

  private apiUrl = 'https://localhost:7128/api/Plant_Types_';

  constructor(private http: HttpClient) {}

  getAllPlantTypes(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
}

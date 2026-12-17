
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LightRequirement {

  private apiUrl = 'https://localhost:7128/api/Light_Requirements_';

  constructor(private http: HttpClient) {}

  getAllLights(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
}

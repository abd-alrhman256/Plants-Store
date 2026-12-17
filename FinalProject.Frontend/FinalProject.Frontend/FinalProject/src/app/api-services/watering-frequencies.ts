
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class WateringFrequency {

  private apiUrl = 'https://localhost:7128/api/Watering_Frequencies_';

  constructor(private http: HttpClient) {}

  getAllWaterings(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
}

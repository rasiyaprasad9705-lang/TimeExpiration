import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class HttpClientService {
  private apiUrl = 'https://localhost:5001/api/'; 

  constructor(private http: HttpClient) { }

  getHello(): Observable<string> {
    return this.http.get(this.apiUrl + '/hello', { responseType: 'text' });
  }
}

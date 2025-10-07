import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';



@Injectable({
  providedIn: 'root'
})
export class Auth {
  // private apiUrl = 'https://localhost:5001/api/auth'; // Change if different
  private apiUrl = 'https://localhost:7020/api/auth/login'; // Change if different
  
  constructor(private http: HttpClient) { }
  
  login(data: { username: string; password: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}`, data);
  }
}

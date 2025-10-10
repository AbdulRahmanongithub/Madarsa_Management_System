import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable , BehaviorSubject} from 'rxjs';
import { map } from 'rxjs/operators';
import  { jwtDecode } from 'jwt-decode';

interface LoginResponse {
  token: string;
}

interface DecodedToken {
  role: string;
  exp: number;
  [key: string]: any;
}
@Injectable({
  providedIn: 'root'
})
export class Auth {
  // private apiUrl = 'https://localhost:5001/api/auth'; // Change if different
  private apiUrl = 'https://localhost:7020/api/auth/login'; // Change if different
    private currentUserRole = new BehaviorSubject<string | null>(null);

  
  constructor(private http: HttpClient) {
        this.loadUserFromStorage();
   }
  
  login(data: { loginID: string; password: string }): Observable<any> {
    return this.http.post<LoginResponse>(this.apiUrl, data).pipe(
      map(response => {
        const token = response.token;
        if (token) {
          localStorage.setItem('token', token);
          const decoded: DecodedToken = jwtDecode(token);
          this.currentUserRole.next(decoded.role);
        }
        return response;
      })
    );
  }
  // 🟢 Load saved user info from localStorage when app starts
  private loadUserFromStorage(): void {
    const token = localStorage.getItem('token');
    if (token) {
      try {
        const decoded: DecodedToken = jwtDecode(token);
        this.currentUserRole.next(decoded.role);
      } catch {
        this.logout();
      }
    }
  }

  // 🟢 Return current user’s role
  getRole(): string | null {
    return this.currentUserRole.value;
  }

  // 🟢 Check if user is logged in
  isLoggedIn(): boolean {
    const token = localStorage.getItem('token');
    if (!token) return false;

    try {
      const decoded: DecodedToken = jwtDecode(token);
      return decoded.exp * 1000 > Date.now(); // Check expiry
    } catch {
      return false;
    }
  }

  // 🟢 Logout and clear everything
  logout(): void {
    localStorage.removeItem('token');
    this.currentUserRole.next(null);
  }
}

import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Auth } from '../services/auth';
import { Router } from '@angular/router';




@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  loginID = '';
  password = '';
  errorMessage = '';
  constructor(private authService: Auth, private router: Router) { }

  onSubmit() {
    const data = { loginID: this.loginID, password: this.password };

    this.authService.login(data).subscribe({
      next: (res: any) => {

        // Save token and user info in local storage
        localStorage.setItem('token', res.token);
        localStorage.setItem('user', JSON.stringify(res.user));
        localStorage.setItem('role', res.user.role);
        alert('Login success!');


        // Role-based redirection
        const role = res.user.role?.toLowerCase();

        if (role === 'admin') {
          this.router.navigate(['/admin']);
        } else if (role === 'teacher') {
          this.router.navigate(['/teacher']);
        } else {
          this.router.navigate(['/home']);
        }
      },
      error: () => {
        this.errorMessage = 'Invalid username or password'
      }
    });
  }
}

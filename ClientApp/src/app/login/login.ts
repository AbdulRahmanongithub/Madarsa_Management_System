import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Auth } from '../services/auth';




@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule,CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
 loginID = '';
  password = '';
  errorMessage = '';
constructor(private authService: Auth) {}

  onSubmit() {
    const data = { loginID: this.loginID, password: this.password };
    this.authService.login(data).subscribe({
      next: res => alert('Login success!'),
      error: err => this.errorMessage = 'Login failed'
    });
  }
}

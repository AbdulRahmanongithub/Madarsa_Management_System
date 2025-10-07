import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Auth } from '../services/auth';




@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
 username = '';
  password = '';
  errorMessage = '';
constructor(private authService: Auth) {}

  onSubmit() {
    const data = { username: this.username, password: this.password };
    this.authService.login(data).subscribe({
      next: res => alert('Login success!'),
      error: err => this.errorMessage = 'Login failed'
    });
  }
}

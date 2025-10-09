import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';



@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {
    searchText: string = '';

  constructor(private router: Router) { }
    onSearch() {
    if (this.searchText.trim()) {
      alert(`Searching for "${this.searchText}"`);
      // Later: redirect to search results page
    }
  }
  logout() {
    localStorage.clear();
    this.router.navigate(['/login']);
  }
}

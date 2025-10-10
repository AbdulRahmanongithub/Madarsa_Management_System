import { Component } from '@angular/core';
import { CommonModule } from '@angular/common'
import { Navbar } from '../../shared/navbar/navbar';


@Component({
  selector: 'app-admin-dashboard',
  imports: [CommonModule, Navbar],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {

}

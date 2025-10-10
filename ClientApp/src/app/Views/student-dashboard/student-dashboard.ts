import { Component } from '@angular/core';
import { CommonModule } from '@angular/common'
import { Navbar } from '../../shared/navbar/navbar';


@Component({
  selector: 'app-student-dashboard',
  imports: [CommonModule,Navbar],
  templateUrl: './student-dashboard.html',
  styleUrl: './student-dashboard.css'
})
export class StudentDashboard {

}

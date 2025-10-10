import { Component } from '@angular/core';
import { CommonModule } from '@angular/common'
import { Navbar } from '../../shared/navbar/navbar';


@Component({
  selector: 'app-tutor-dashboard',
  imports: [CommonModule,Navbar],
  templateUrl: './tutor-dashboard.html',
  styleUrl: './tutor-dashboard.css'
})
export class TutorDashboard {

}

import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Home } from './home/home';
import { AuthGuard } from './auth-guard';
import {AdminDashboard } from './Views/admin-dashboard/admin-dashboard';
import { StudentDashboard } from './Views/student-dashboard/student-dashboard';
import { TutorDashboard } from './Views/tutor-dashboard/tutor-dashboard';




export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' }, // default redirect
    { path: 'login', component: Login },
    { path: 'home', component: Home, canActivate: [AuthGuard] },
      // Only Admin can access
  { path: 'admin', component: AdminDashboard, canActivate: [AuthGuard], data: { role: 'Admin' } },

  // Only Student can access
  { path: 'student', component: StudentDashboard, canActivate: [AuthGuard], data: { role: 'Student' } },

    // Only Tutor can access
  { path: 'Tutor', component: TutorDashboard, canActivate: [AuthGuard], data: { role: 'Tutor' } },

  
  
  // Optional unauthorized route
  { path: 'unauthorized', loadComponent: () => import('./unauthorized/unauthorized').then(m => m.Unauthorized) }

];
